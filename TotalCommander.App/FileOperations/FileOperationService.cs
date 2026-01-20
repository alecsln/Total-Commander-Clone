using System.IO;

namespace TotalCommander.App.FileOperations;

public class FileOperationService : IFileOperationService
{
    public async Task<FileOperationResult> CopyAsync(List<string> sourcePaths, string targetPath, IProgress<FileOperationProgress>? progress = null, System.Threading.CancellationToken cancellationToken = default)
    {
        var operation = new CopyOperation();
        var context = new FileOperationContext
        {
            SourcePaths = sourcePaths,
            TargetPath = targetPath,
            Progress = progress,
            CancellationToken = cancellationToken
        };
        return await operation.ExecuteAsync(context);
    }

    public async Task<FileOperationResult> MoveAsync(List<string> sourcePaths, string targetPath, IProgress<FileOperationProgress>? progress = null, System.Threading.CancellationToken cancellationToken = default)
    {
        var operation = new MoveOperation();
        var context = new FileOperationContext
        {
            SourcePaths = sourcePaths,
            TargetPath = targetPath,
            Progress = progress,
            CancellationToken = cancellationToken
        };
        return await operation.ExecuteAsync(context);
    }

    public async Task<FileOperationResult> DeleteAsync(List<string> sourcePaths, IProgress<FileOperationProgress>? progress = null, System.Threading.CancellationToken cancellationToken = default)
    {
        var operation = new DeleteOperation();
        var context = new FileOperationContext
        {
            SourcePaths = sourcePaths,
            Progress = progress,
            CancellationToken = cancellationToken
        };
        return await operation.ExecuteAsync(context);
    }

    public async Task<FileOperationResult> CreateDirectoryAsync(string path, System.Threading.CancellationToken cancellationToken = default)
    {
        var operation = new CreateDirectoryOperation();
        var context = new FileOperationContext
        {
            SourcePaths = new List<string> { path },
            CancellationToken = cancellationToken
        };
        return await operation.ExecuteAsync(context);
    }
}
