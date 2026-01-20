namespace TotalCommander.App.FileOperations;

public interface IFileOperationService
{
    Task<FileOperationResult> CopyAsync(List<string> sourcePaths, string targetPath, IProgress<FileOperationProgress>? progress = null, System.Threading.CancellationToken cancellationToken = default);
    Task<FileOperationResult> MoveAsync(List<string> sourcePaths, string targetPath, IProgress<FileOperationProgress>? progress = null, System.Threading.CancellationToken cancellationToken = default);
    Task<FileOperationResult> DeleteAsync(List<string> sourcePaths, IProgress<FileOperationProgress>? progress = null, System.Threading.CancellationToken cancellationToken = default);
    Task<FileOperationResult> CreateDirectoryAsync(string path, System.Threading.CancellationToken cancellationToken = default);
}
