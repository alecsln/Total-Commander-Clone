using TotalCommander.App.FileOperations;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class CopyCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public CopyCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_Copy;
    public string DisplayName => "Copy";

    public bool CanExecute(CommandContext context) => context.SelectedPaths.Count > 0 && !string.IsNullOrEmpty(context.TargetPath);

    public void Execute(CommandContext context)
    {
        if (context.SelectedPaths.Count == 0 || string.IsNullOrEmpty(context.TargetPath))
            return;

        var operation = new CopyOperation();
        var operationContext = new FileOperationContext
        {
            SourcePaths = context.SelectedPaths,
            TargetPath = context.TargetPath,
            ConflictResolver = new WpfFileConflictResolver(System.Windows.Application.Current.MainWindow)
        };

        _mainViewModel.OperationQueue.Enqueue(operation, operationContext);
    }
}
