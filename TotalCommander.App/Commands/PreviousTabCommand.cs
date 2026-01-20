using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class PreviousTabCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public PreviousTabCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => TabCommandIds.cm_PreviousTab;
    public string DisplayName => "Previous Tab";

    public bool CanExecute(CommandContext context) => _mainViewModel.ActivePanel.Tabs.Count > 1;

    public void Execute(CommandContext context)
    {
        _mainViewModel.PreviousTab();
    }
}
