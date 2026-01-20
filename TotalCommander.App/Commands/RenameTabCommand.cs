using TotalCommander.App.Models;
using TotalCommander.App.ViewModels;
using TotalCommander.App.Views;

namespace TotalCommander.App.Commands;

public class RenameTabCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public RenameTabCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => TabCommandIds.cm_RenameTab;
    public string DisplayName => "Rename / Lock Tab";

    public bool CanExecute(CommandContext context) => _mainViewModel.ActivePanelWithTabs?.ActiveTab != null;

    public void Execute(CommandContext context)
    {
        var tab = _mainViewModel.ActivePanelWithTabs?.ActiveTab;
        if (tab == null) return;

        var dialog = new RenameTabDialog(tab.TabTitle, tab.LockMode);
        if (dialog.ShowDialog() == true)
        {
            if (!string.IsNullOrWhiteSpace(dialog.NewTabTitle))
            {
                tab.CustomTabTitle = dialog.NewTabTitle;
            }
            tab.LockMode = dialog.SelectedLockMode;
        }
    }
}
