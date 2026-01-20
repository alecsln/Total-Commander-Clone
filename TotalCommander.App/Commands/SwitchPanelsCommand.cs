using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class SwitchPanelsCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public SwitchPanelsCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_SwitchPanels;
    public string DisplayName => "Switch Panels";

    public bool CanExecute(CommandContext context) => true;

    public void Execute(CommandContext context)
    {
        _mainViewModel.SwitchActivePanel();
    }
}
