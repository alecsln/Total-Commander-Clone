using System.Windows;
using TotalCommander.App.FileOperations;

namespace TotalCommander.App.Views;

public partial class ProgressDialog : Window
{
    public event EventHandler? CancelRequested;

    public ProgressDialog()
    {
        InitializeComponent();
    }

    public void UpdateProgress(FileOperationProgress progress)
    {
        OperationNameText.Text = progress.OperationName;
        
        if (!string.IsNullOrEmpty(progress.CurrentFile))
        {
            CurrentFileText.Text = progress.CurrentFile;
            CurrentFileText.Visibility = Visibility.Visible;
        }
        else
        {
            CurrentFileText.Visibility = Visibility.Collapsed;
        }

        ProgressBar.Value = progress.PercentComplete;
        ProgressBar.Maximum = 100;

        var progressText = $"Files: {progress.FilesProcessed}";
        if (progress.TotalFiles > 0)
        {
            progressText += $" / {progress.TotalFiles}";
        }

        if (progress.TotalBytes > 0)
        {
            progressText += $" | {FormatBytes(progress.BytesProcessed)} / {FormatBytes(progress.TotalBytes)}";
        }

        ProgressText.Text = progressText;

        if (progress.IsCompleted)
        {
            CancelButton.Content = "Close";
            CancelButton.IsEnabled = true;
            
            if (!string.IsNullOrEmpty(progress.ErrorMessage))
            {
                ProgressText.Text = $"Error: {progress.ErrorMessage}";
                ProgressText.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProgressText.Text.Contains("Error") || CancelButton.Content.ToString() == "Close")
        {
            DialogResult = true;
            Close();
        }
        else
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
            CancelButton.IsEnabled = false;
            CancelButton.Content = "Cancelling...";
        }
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
