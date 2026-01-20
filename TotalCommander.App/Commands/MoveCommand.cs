using TotalCommander.App.FileOperations;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class MoveCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public MoveCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_Move;
    public string DisplayName => "Move";

    public bool CanExecute(CommandContext context) => context.SelectedPaths.Count > 0 && !string.IsNullOrEmpty(context.TargetPath);

    public void Execute(CommandContext context)
    {
        if (context.SelectedPaths.Count == 0 || string.IsNullOrEmpty(context.TargetPath))
            return;

        var operation = new MoveOperation();
        var operationContext = new FileOperationContext
        {
            SourcePaths = context.SelectedPaths,
            TargetPath = context.TargetPath,
            ConflictResolver = new WpfFileConflictResolver(System.Windows.Application.Current.MainWindow)
        };

        _mainViewModel.OperationQueue.Enqueue(operation, operationContext);
    }
}
