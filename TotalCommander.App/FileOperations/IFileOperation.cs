namespace TotalCommander.App.FileOperations;

public interface IFileOperation
{
    string OperationName { get; }
    Task<FileOperationResult> ExecuteAsync(FileOperationContext context);
}
