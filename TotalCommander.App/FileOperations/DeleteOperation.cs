using System.IO;

namespace TotalCommander.App.FileOperations;

public class DeleteOperation : IFileOperation
{
    public string OperationName => "Delete";

    public async Task<FileOperationResult> ExecuteAsync(FileOperationContext context)
    {
        var result = new FileOperationResult();
        int filesProcessed = 0;
        int directoriesProcessed = 0;
        long bytesProcessed = 0;

        try
        {
            var totalBytes = await FileOperationHelper.CalculateTotalSizeAsync(context.SourcePaths, context.CancellationToken);
            var totalFiles = CountFiles(context.SourcePaths);

            context.Progress?.Report(new FileOperationProgress
            {
                OperationName = OperationName,
                TotalFiles = totalFiles,
                TotalBytes = totalBytes
            });

            foreach (var sourcePath in context.SourcePaths)
            {
                context.CancellationToken.ThrowIfCancellationRequested();

                if (File.Exists(sourcePath))
                {
                    var fileResult = await DeleteFileAsync(sourcePath, context);
                    filesProcessed += fileResult.FilesProcessed;
                    bytesProcessed += fileResult.BytesProcessed;
                }
                else if (Directory.Exists(sourcePath))
                {
                    var dirResult = await DeleteDirectoryAsync(sourcePath, context);
                    filesProcessed += dirResult.FilesProcessed;
                    directoriesProcessed += dirResult.DirectoriesProcessed;
                    bytesProcessed += dirResult.BytesProcessed;
                }
            }

            result = FileOperationResult.SuccessResult(filesProcessed, directoriesProcessed, bytesProcessed);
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
        finally
        {
            context.Progress?.Report(new FileOperationProgress
            {
                OperationName = OperationName,
                IsCompleted = true,
                FilesProcessed = filesProcessed,
                TotalFiles = filesProcessed,
                BytesProcessed = bytesProcessed,
                TotalBytes = bytesProcessed
            });
        }

        return result;
    }

    private async Task<(int FilesProcessed, long BytesProcessed)> DeleteFileAsync(string filePath, FileOperationContext context)
    {
        context.CancellationToken.ThrowIfCancellationRequested();

        var fileName = Path.GetFileName(filePath);
        var fileInfo = new FileInfo(filePath);
        var fileSize = fileInfo.Length;

        context.Progress?.Report(new FileOperationProgress
        {
            OperationName = OperationName,
            CurrentFile = fileName
        });

        File.Delete(filePath);
        return (1, fileSize);
    }

    private async Task<(int FilesProcessed, int DirectoriesProcessed, long BytesProcessed)> DeleteDirectoryAsync(string directoryPath, FileOperationContext context)
    {
        context.CancellationToken.ThrowIfCancellationRequested();

        var dirName = Path.GetFileName(directoryPath);

        context.Progress?.Report(new FileOperationProgress
        {
            OperationName = OperationName,
            CurrentFile = dirName
        });

        int filesProcessed = 0;
        int dirsProcessed = 0;
        long bytesProcessed = 0;

        // Delete files first
        var files = Directory.GetFiles(directoryPath);
        foreach (var file in files)
        {
            var result = await DeleteFileAsync(file, context);
            filesProcessed += result.FilesProcessed;
            bytesProcessed += result.BytesProcessed;
        }

        // Delete subdirectories
        var subdirs = Directory.GetDirectories(directoryPath);
        foreach (var subdir in subdirs)
        {
            var result = await DeleteDirectoryAsync(subdir, context);
            filesProcessed += result.FilesProcessed;
            dirsProcessed += result.DirectoriesProcessed;
            bytesProcessed += result.BytesProcessed;
        }

        // Delete the directory itself
        Directory.Delete(directoryPath, false);
        return (filesProcessed, dirsProcessed + 1, bytesProcessed);
    }

    private int CountFiles(List<string> paths)
    {
        int count = 0;
        foreach (var path in paths)
        {
            if (File.Exists(path))
            {
                count++;
            }
            else if (Directory.Exists(path))
            {
                count += CountFilesInDirectory(path);
            }
        }
        return count;
    }

    private int CountFilesInDirectory(string directory)
    {
        int count = 0;
        try
        {
            count += Directory.GetFiles(directory).Length;
            foreach (var subdir in Directory.GetDirectories(directory))
            {
                count += CountFilesInDirectory(subdir);
            }
        }
        catch { }
        return count;
    }
}
