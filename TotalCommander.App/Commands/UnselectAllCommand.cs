using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class UnselectAllCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public UnselectAllCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_UnselectAll;
    public string DisplayName => "Unselect All";

    public bool CanExecute(CommandContext context) => true;

    public void Execute(CommandContext context)
    {
        _mainViewModel.ActivePanel.UnselectAll();
    }
}
