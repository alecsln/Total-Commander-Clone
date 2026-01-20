using System.IO;

namespace TotalCommander.App.FileOperations;

public class FileConflict
{
    public string SourcePath { get; set; } = string.Empty;
    public string TargetPath { get; set; } = string.Empty;
    public FileInfo? SourceInfo { get; set; }
    public FileInfo? TargetInfo { get; set; }
    public bool IsDirectory { get; set; }

    public static FileConflict Create(string sourcePath, string targetPath)
    {
        var conflict = new FileConflict
        {
            SourcePath = sourcePath,
            TargetPath = targetPath
        };

        if (File.Exists(sourcePath))
        {
            conflict.SourceInfo = new FileInfo(sourcePath);
            conflict.IsDirectory = false;
        }
        else if (Directory.Exists(sourcePath))
        {
            conflict.IsDirectory = true;
        }

        if (File.Exists(targetPath))
        {
            conflict.TargetInfo = new FileInfo(targetPath);
        }

        return conflict;
    }
}
