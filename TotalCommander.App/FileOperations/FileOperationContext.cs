namespace TotalCommander.App.FileOperations;

public class FileOperationContext
{
    public List<string> SourcePaths { get; set; } = new();
    public string TargetPath { get; set; } = string.Empty;
    public bool OverwriteExisting { get; set; } = false;
    public System.Threading.CancellationToken CancellationToken { get; set; }
    public IProgress<FileOperationProgress>? Progress { get; set; }
    public IFileConflictResolver? ConflictResolver { get; set; }
}
