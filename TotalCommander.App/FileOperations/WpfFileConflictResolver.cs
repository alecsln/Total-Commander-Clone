using System.Windows;

namespace TotalCommander.App.FileOperations;

/// <summary>
/// WPF-based conflict resolver that shows UI dialog
/// </summary>
public class WpfFileConflictResolver : IFileConflictResolver
{
    private FileConflictResolution? _cachedResolution;
    private readonly Window? _owner;

    public WpfFileConflictResolver(Window? owner = null)
    {
        _owner = owner;
    }

    public async Task<FileConflictResolution> ResolveAsync(FileConflict conflict, System.Threading.CancellationToken cancellationToken)
    {
        // If we have a cached "apply to all" resolution, use it
        if (_cachedResolution != null && _cachedResolution.ApplyToAll)
        {
            return _cachedResolution;
        }

        // Show dialog on UI thread
        var tcs = new TaskCompletionSource<FileConflictResolution>();

        Application.Current.Dispatcher.Invoke(() =>
        {
            try
            {
                var dialog = new Views.OverwriteDialog(conflict)
                {
                    Owner = _owner
                };

                var result = dialog.ShowDialog();
                var resolution = dialog.Resolution ?? FileConflictResolution.Skip();

                // Cache if "apply to all" is selected
                if (resolution.ApplyToAll)
                {
                    _cachedResolution = resolution;
                }

                tcs.SetResult(resolution);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return await tcs.Task;
    }
}
