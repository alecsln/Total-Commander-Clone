namespace TotalCommander.App.FileOperations;

public class FileOperationResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int FilesProcessed { get; set; }
    public int DirectoriesProcessed { get; set; }
    public long BytesProcessed { get; set; }
    public List<string> Errors { get; set; } = new();

    public static FileOperationResult SuccessResult(int filesProcessed, int directoriesProcessed, long bytesProcessed)
    {
        return new FileOperationResult
        {
            Success = true,
            FilesProcessed = filesProcessed,
            DirectoriesProcessed = directoriesProcessed,
            BytesProcessed = bytesProcessed
        };
    }

    public static FileOperationResult FailureResult(string errorMessage)
    {
        return new FileOperationResult
        {
            Success = false,
            ErrorMessage = errorMessage
        };
    }
}
