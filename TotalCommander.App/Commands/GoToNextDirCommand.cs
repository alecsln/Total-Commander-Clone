using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class GoToNextDirCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public GoToNextDirCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_GoToNextDir;
    public string DisplayName => "Go Forward";

    public bool CanExecute(CommandContext context) => _mainViewModel.ActivePanel.CanGoForward;

    public void Execute(CommandContext context)
    {
        _mainViewModel.ActivePanel.GoForward();
    }
}
