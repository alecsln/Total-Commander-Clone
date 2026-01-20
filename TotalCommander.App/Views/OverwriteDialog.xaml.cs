using System.IO;
using System.Windows;
using TotalCommander.App.FileOperations;

namespace TotalCommander.App.Views;

public partial class OverwriteDialog : Window
{
    private readonly FileConflict _conflict;
    public FileConflictResolution? Resolution { get; private set; }

    public OverwriteDialog(FileConflict conflict)
    {
        InitializeComponent();
        _conflict = conflict;
        LoadConflictInfo();
    }

    private void LoadConflictInfo()
    {
        ConflictMessage.Text = $"The destination already contains a file named '{Path.GetFileName(_conflict.TargetPath)}'.";

        // Source file info
        if (_conflict.SourceInfo != null)
        {
            SourceName.Text = _conflict.SourceInfo.Name;
            SourceSize.Text = $"Size: {FormatBytes(_conflict.SourceInfo.Length)}";
            SourceDate.Text = $"Modified: {_conflict.SourceInfo.LastWriteTime:yyyy-MM-dd HH:mm:ss}";
        }
        else
        {
            SourceName.Text = Path.GetFileName(_conflict.SourcePath);
            SourceSize.Text = "Size: Unknown";
            SourceDate.Text = "Modified: Unknown";
        }

        // Target file info
        if (_conflict.TargetInfo != null)
        {
            TargetName.Text = _conflict.TargetInfo.Name;
            TargetSize.Text = $"Size: {FormatBytes(_conflict.TargetInfo.Length)}";
            TargetDate.Text = $"Modified: {_conflict.TargetInfo.LastWriteTime:yyyy-MM-dd HH:mm:ss}";
        }
        else
        {
            TargetName.Text = Path.GetFileName(_conflict.TargetPath);
            TargetSize.Text = "Size: Unknown";
            TargetDate.Text = "Modified: Unknown";
        }
    }

    private void Overwrite_Click(object sender, RoutedEventArgs e)
    {
        Resolution = FileConflictResolution.Overwrite(ApplyToAllCheckBox.IsChecked == true);
        DialogResult = true;
        Close();
    }

    private void Skip_Click(object sender, RoutedEventArgs e)
    {
        Resolution = FileConflictResolution.Skip(ApplyToAllCheckBox.IsChecked == true);
        DialogResult = true;
        Close();
    }

    private void Rename_Click(object sender, RoutedEventArgs e)
    {
        var inputDialog = new InputDialog("Rename File", "Enter new name:", Path.GetFileName(_conflict.SourcePath));
        if (inputDialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(inputDialog.Result))
        {
            Resolution = FileConflictResolution.Rename(inputDialog.Result);
            DialogResult = true;
            Close();
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Resolution = FileConflictResolution.Cancel();
        DialogResult = false;
        Close();
    }

    private static string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
