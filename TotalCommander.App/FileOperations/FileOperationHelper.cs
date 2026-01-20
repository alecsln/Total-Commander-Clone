using System.IO;

namespace TotalCommander.App.FileOperations;

internal static class FileOperationHelper
{
    public static async Task<long> CalculateTotalSizeAsync(List<string> paths, System.Threading.CancellationToken cancellationToken)
    {
        long totalSize = 0;
        
        foreach (var path in paths)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            if (File.Exists(path))
            {
                var fileInfo = new FileInfo(path);
                totalSize += fileInfo.Length;
            }
            else if (Directory.Exists(path))
            {
                totalSize += await CalculateDirectorySizeAsync(path, cancellationToken);
            }
        }
        
        return totalSize;
    }

    private static async Task<long> CalculateDirectorySizeAsync(string directoryPath, System.Threading.CancellationToken cancellationToken)
    {
        long size = 0;
        
        try
        {
            var files = Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                try
                {
                    var fileInfo = new FileInfo(file);
                    size += fileInfo.Length;
                }
                catch
                {
                    // Skip inaccessible files
                }
            }
        }
        catch
        {
            // Skip inaccessible directories
        }
        
        return size;
    }

    public static List<string> ExpandPaths(List<string> paths)
    {
        var expanded = new List<string>();
        
        foreach (var path in paths)
        {
            if (File.Exists(path))
            {
                expanded.Add(path);
            }
            else if (Directory.Exists(path))
            {
                expanded.Add(path);
                // Directories are handled recursively during operation
            }
        }
        
        return expanded;
    }

    public static string GetUniqueTargetPath(string sourcePath, string targetDirectory)
    {
        var fileName = Path.GetFileName(sourcePath);
        var targetPath = Path.Combine(targetDirectory, fileName);
        
        if (!File.Exists(targetPath) && !Directory.Exists(targetPath))
        {
            return targetPath;
        }
        
        // Generate unique name (for now, just append number - overwrite handling comes later)
        var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName);
        int counter = 1;
        
        do
        {
            var newFileName = $"{nameWithoutExt} ({counter}){extension}";
            targetPath = Path.Combine(targetDirectory, newFileName);
            counter++;
        } while (File.Exists(targetPath) || Directory.Exists(targetPath));
        
        return targetPath;
    }
}
