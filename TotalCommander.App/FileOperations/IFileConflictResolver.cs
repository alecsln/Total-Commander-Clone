namespace TotalCommander.App.FileOperations;

public interface IFileConflictResolver
{
    Task<FileConflictResolution> ResolveAsync(FileConflict conflict, System.Threading.CancellationToken cancellationToken);
}
