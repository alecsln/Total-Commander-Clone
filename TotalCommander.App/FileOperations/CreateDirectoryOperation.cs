using System.IO;

namespace TotalCommander.App.FileOperations;

public class CreateDirectoryOperation : IFileOperation
{
    public string OperationName => "Create Directory";

    public async Task<FileOperationResult> ExecuteAsync(FileOperationContext context)
    {
        var result = new FileOperationResult();

        try
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            if (context.SourcePaths.Count == 0)
            {
                return FileOperationResult.FailureResult("No path provided");
            }

            var path = context.SourcePaths[0];

            if (Directory.Exists(path))
            {
                return FileOperationResult.FailureResult("Directory already exists");
            }

            Directory.CreateDirectory(path);

            result = FileOperationResult.SuccessResult(0, 1, 0);
        }
        catch (OperationCanceledException)
        {
            result = FileOperationResult.FailureResult("Operation cancelled");
        }
        catch (Exception ex)
        {
            result = FileOperationResult.FailureResult(ex.Message);
            result.Errors.Add(ex.Message);
        }

        await Task.CompletedTask;
        return result;
    }
}
