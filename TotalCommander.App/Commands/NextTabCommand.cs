using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class NextTabCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public NextTabCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => TabCommandIds.cm_NextTab;
    public string DisplayName => "Next Tab";

    public bool CanExecute(CommandContext context) => _mainViewModel.ActivePanel.Tabs.Count > 1;

    public void Execute(CommandContext context)
    {
        _mainViewModel.NextTab();
    }
}
