using System.Windows;
using TotalCommander.App.FileOperations;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class DeleteCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public DeleteCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_Delete;
    public string DisplayName => "Delete";

    public bool CanExecute(CommandContext context) => context.SelectedPaths.Count > 0;

    public void Execute(CommandContext context)
    {
        if (context.SelectedPaths.Count == 0)
            return;

        // Simple confirmation dialog
        var message = $"Delete {context.SelectedPaths.Count} item(s)?";
        var result = MessageBox.Show(message, "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
        
        if (result != MessageBoxResult.Yes)
            return;

        var operation = new DeleteOperation();
        var operationContext = new FileOperationContext
        {
            SourcePaths = context.SelectedPaths
        };

        _mainViewModel.OperationQueue.Enqueue(operation, operationContext);
    }
}
