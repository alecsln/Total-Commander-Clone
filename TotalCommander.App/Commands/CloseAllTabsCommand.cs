using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class CloseAllTabsCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public CloseAllTabsCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => TabCommandIds.cm_CloseAllTabs;
    public string DisplayName => "Close All Tabs";

    public bool CanExecute(CommandContext context) => true;

    public void Execute(CommandContext context)
    {
        _mainViewModel.ActivePanelWithTabs?.CloseAllTabs();
    }
}
