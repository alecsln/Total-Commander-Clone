namespace TotalCommander.App.ViewModels;

public class CommandLineViewModel : ViewModelBase
{
    private string _commandText = string.Empty;

    public string CommandText
    {
        get => _commandText;
        set => SetProperty(ref _commandText, value);
    }

    public void InsertCurrentFileName(FilePanelViewModelWithTabs panel)
    {
        var selectedItem = panel.ActiveTab?.SelectedItem;
        if (selectedItem != null && !selectedItem.IsDirectory)
        {
            CommandText += selectedItem.Name;
        }
    }

    public void InsertFullPath(FilePanelViewModelWithTabs panel)
    {
        var selectedItem = panel.ActiveTab?.SelectedItem;
        if (selectedItem != null)
        {
            var quoted = $"\"{selectedItem.FullPath}\"";
            CommandText += quoted;
        }
    }

    public void Execute(FilePanelViewModelWithTabs panel)
    {
        if (string.IsNullOrWhiteSpace(CommandText)) return;

        try
        {
            var processInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c {CommandText}",
                WorkingDirectory = panel.CurrentDirectory,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            System.Diagnostics.Process.Start(processInfo);
            CommandText = string.Empty;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error executing command: {ex.Message}");
        }
    }
}
