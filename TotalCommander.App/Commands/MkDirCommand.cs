using System.IO;
using TotalCommander.App.FileOperations;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class MkDirCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public MkDirCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => CommandId.cm_MkDir;
    public string DisplayName => "Create Directory";

    public bool CanExecute(CommandContext context) => true;

    public void Execute(CommandContext context)
    {
        var inputDialog = new Views.InputDialog("Create Directory", "Enter directory name:", "New Folder");
        if (inputDialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(inputDialog.Result))
        {
            var fullPath = Path.Combine(_mainViewModel.ActivePanel.CurrentDirectory, inputDialog.Result);
            
            var operation = new CreateDirectoryOperation();
            var operationContext = new FileOperationContext
            {
                SourcePaths = new List<string> { fullPath }
            };

            _mainViewModel.OperationQueue.Enqueue(operation, operationContext);
        }
    }
}
