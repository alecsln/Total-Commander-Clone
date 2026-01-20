using TotalCommander.App.Models;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class SelectCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public SelectCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_Select;
    public string DisplayName => "Select";

    public bool CanExecute(CommandContext context) => context.Parameter is FileItem;

    public void Execute(CommandContext context)
    {
        if (context.Parameter is FileItem item)
        {
            _mainViewModel.ActivePanel.ToggleSelection(item);
        }
    }
}
