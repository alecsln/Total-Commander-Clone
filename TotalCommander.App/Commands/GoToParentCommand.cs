using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class GoToParentCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public GoToParentCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_GoToParent;
    public string DisplayName => "Go to Parent Directory";

    public bool CanExecute(CommandContext context) => _mainViewModel.ActivePanel.CanGoToParent;

    public void Execute(CommandContext context)
    {
        _mainViewModel.ActivePanel.GoToParent();
    }
}
