using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class SelectAllCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public SelectAllCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_SelectAll;
    public string DisplayName => "Select All";

    public bool CanExecute(CommandContext context) => true;

    public void Execute(CommandContext context)
    {
        _mainViewModel.ActivePanel.SelectAll();
    }
}
