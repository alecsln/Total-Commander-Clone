using System.IO;

namespace TotalCommander.App.FileOperations;

public class MoveOperation : IFileOperation
{
    public string OperationName => "Move";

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
                    var fileResult = await MoveFileAsync(sourcePath, context.TargetPath, context);
                    filesProcessed += fileResult.FilesProcessed;
                    bytesProcessed += fileResult.BytesProcessed;
                }
                else if (Directory.Exists(sourcePath))
                {
                    var dirResult = await MoveDirectoryAsync(sourcePath, context.TargetPath, context);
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

    private async Task<(int FilesProcessed, long BytesProcessed)> MoveFileAsync(string sourceFile, string targetDirectory, FileOperationContext context)
    {
        context.CancellationToken.ThrowIfCancellationRequested();

        var fileName = Path.GetFileName(sourceFile);
        var targetPath = Path.Combine(targetDirectory, fileName);

        // Handle conflicts
        if (File.Exists(targetPath))
        {
            var resolver = context.ConflictResolver ?? new DefaultFileConflictResolver();
            var conflict = FileConflict.Create(sourceFile, targetPath);
            var resolution = await resolver.ResolveAsync(conflict, context.CancellationToken);

            switch (resolution.Action)
            {
                case FileConflictAction.Skip:
                    return (0, 0); // Skip this file
                
                case FileConflictAction.Cancel:
                    throw new OperationCanceledException("User cancelled operation");
                
                case FileConflictAction.Rename:
                    if (!string.IsNullOrEmpty(resolution.NewName))
                    {
                        targetPath = Path.Combine(targetDirectory, resolution.NewName);
                    }
                    break;
                
                case FileConflictAction.Overwrite:
                    // Continue with overwrite
                    break;
            }
        }

        Directory.CreateDirectory(targetDirectory);

        var fileInfo = new FileInfo(sourceFile);
        var fileSize = fileInfo.Length;

        context.Progress?.Report(new FileOperationProgress
        {
            OperationName = OperationName,
            CurrentFile = fileName
        });

        // Try simple move first (fast if same drive)
        try
        {
            File.Move(sourceFile, targetPath, context.OverwriteExisting);
        }
        catch
        {
            // Fallback to copy + delete if cross-drive
            await CopyThenDeleteAsync(sourceFile, targetPath, context, fileSize);
        }

        return (1, fileSize);
    }

    private async Task CopyThenDeleteAsync(string sourceFile, string targetPath, FileOperationContext context, long fileSize)
    {
        var buffer = new byte[81920];
        using (var sourceStream = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read, buffer.Length, true))
        using (var targetStream = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None, buffer.Length, true))
        {
            int bytesRead;
            long copied = 0;
            while ((bytesRead = await sourceStream.ReadAsync(buffer, 0, buffer.Length, context.CancellationToken)) > 0)
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                await targetStream.WriteAsync(buffer, 0, bytesRead, context.CancellationToken);
                copied += bytesRead;

                context.Progress?.Report(new FileOperationProgress
                {
                    OperationName = OperationName,
                    CurrentFile = Path.GetFileName(sourceFile),
                    BytesProcessed = copied
                });
            }
        }

        File.Delete(sourceFile);
    }

    private async Task<(int FilesProcessed, int DirectoriesProcessed, long BytesProcessed)> MoveDirectoryAsync(string sourceDir, string targetDir, FileOperationContext context)
    {
        context.CancellationToken.ThrowIfCancellationRequested();

        var dirName = Path.GetFileName(sourceDir);
        var newTargetDir = Path.Combine(targetDir, dirName);

        // Try simple move first
        try
        {
            Directory.Move(sourceDir, newTargetDir);
            // Count moved files for progress
            var movedFiles = CountFilesInDirectory(newTargetDir);
            var movedBytes = await FileOperationHelper.CalculateTotalSizeAsync(new List<string> { newTargetDir }, context.CancellationToken);
            return (movedFiles, 1, movedBytes);
        }
        catch
        {
            // Fallback to copy + delete
        }

        Directory.CreateDirectory(newTargetDir);
        int dirsProcessed = 1;
        int filesProcessed = 0;
        long bytesProcessed = 0;

        var files = Directory.GetFiles(sourceDir);
        foreach (var file in files)
        {
            var result = await MoveFileAsync(file, newTargetDir, context);
            filesProcessed += result.FilesProcessed;
            bytesProcessed += result.BytesProcessed;
        }

        var subdirs = Directory.GetDirectories(sourceDir);
        foreach (var subdir in subdirs)
        {
            var result = await MoveDirectoryAsync(subdir, newTargetDir, context);
            filesProcessed += result.FilesProcessed;
            dirsProcessed += result.DirectoriesProcessed;
            bytesProcessed += result.BytesProcessed;
        }

        Directory.Delete(sourceDir, false);
        return (filesProcessed, dirsProcessed, bytesProcessed);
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
