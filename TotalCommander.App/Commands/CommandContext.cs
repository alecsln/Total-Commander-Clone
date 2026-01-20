namespace TotalCommander.App.Commands;

public class CommandContext
{
    public string? SourcePath { get; set; }
    public string? TargetPath { get; set; }
    public List<string> SelectedPaths { get; set; } = new();
    public object? Parameter { get; set; }
}
