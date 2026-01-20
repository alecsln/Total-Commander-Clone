using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class GoToPreviousDirCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public GoToPreviousDirCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_GoToPreviousDir;
    public string DisplayName => "Go Back";

    public bool CanExecute(CommandContext context) => _mainViewModel.ActivePanel.CanGoBack;

    public void Execute(CommandContext context)
    {
        _mainViewModel.ActivePanel.GoBack();
    }
}
