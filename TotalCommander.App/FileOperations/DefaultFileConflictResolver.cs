namespace TotalCommander.App.FileOperations;

/// <summary>
/// Default headless resolver that skips all conflicts
/// </summary>
public class DefaultFileConflictResolver : IFileConflictResolver
{
    public Task<FileConflictResolution> ResolveAsync(FileConflict conflict, System.Threading.CancellationToken cancellationToken)
    {
        // Default behavior: skip conflicting files
        return Task.FromResult(FileConflictResolution.Skip(applyToAll: true));
    }
}
