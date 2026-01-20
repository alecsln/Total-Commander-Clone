using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class DuplicateTabCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public DuplicateTabCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => TabCommandIds.cm_DuplicateTab;
    public string DisplayName => "Duplicate This Tab";

    public bool CanExecute(CommandContext context)
    {
        var panel = _mainViewModel.ActivePanelWithTabs;
        return panel?.ActiveTab != null && panel.ActiveTab.LockMode != Models.TabLockMode.NavigationAllowed;
    }

    public void Execute(CommandContext context)
    {
        var panel = _mainViewModel.ActivePanelWithTabs;
        if (panel?.ActiveTab != null)
        {
            panel.DuplicateTab(panel.ActiveTab);
        }
    }
}
