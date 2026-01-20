using System.IO;

namespace TotalCommander.App.Models;

public class FileItem
{
    public string Name { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public bool IsDirectory { get; set; }
    public long Size { get; set; }
    public DateTime LastWriteTime { get; set; }
    public FileAttributes Attributes { get; set; }
    public bool IsSelected { get; set; }
    public bool IsParentDirectory => Name == "..";

    public static FileItem CreateParentDirectory(string currentPath)
    {
        var parentPath = Directory.GetParent(currentPath)?.FullName ?? currentPath;
        return new FileItem
        {
            Name = "..",
            FullPath = parentPath,
            IsDirectory = true,
            LastWriteTime = DateTime.MinValue,
            Attributes = FileAttributes.Directory
        };
    }
}
