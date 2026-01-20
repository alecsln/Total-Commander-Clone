namespace TotalCommander.App.Commands;

public interface ICommandHandler
{
    string CommandId { get; }
    string DisplayName { get; }
    bool CanExecute(CommandContext context);
    void Execute(CommandContext context);
}
