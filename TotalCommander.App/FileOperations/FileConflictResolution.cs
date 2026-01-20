namespace TotalCommander.App.FileOperations;

public enum FileConflictAction
{
    Overwrite,
    Skip,
    Rename,
    Cancel
}

public class FileConflictResolution
{
    public FileConflictAction Action { get; set; }
    public string? NewName { get; set; }
    public bool ApplyToAll { get; set; }

    public static FileConflictResolution Overwrite(bool applyToAll = false) =>
        new() { Action = FileConflictAction.Overwrite, ApplyToAll = applyToAll };

    public static FileConflictResolution Skip(bool applyToAll = false) =>
        new() { Action = FileConflictAction.Skip, ApplyToAll = applyToAll };

    public static FileConflictResolution Rename(string newName) =>
        new() { Action = FileConflictAction.Rename, NewName = newName };

    public static FileConflictResolution Cancel() =>
        new() { Action = FileConflictAction.Cancel };
}
