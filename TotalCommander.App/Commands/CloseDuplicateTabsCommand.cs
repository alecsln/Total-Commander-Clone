using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class CloseDuplicateTabsCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public CloseDuplicateTabsCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => TabCommandIds.cm_CloseDuplicateTabs;
    public string DisplayName => "Close Duplicate Tabs";

    public bool CanExecute(CommandContext context) => true;

    public void Execute(CommandContext context)
    {
        _mainViewModel.ActivePanelWithTabs?.CloseDuplicateTabs();
    }
}
