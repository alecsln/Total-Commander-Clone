using System.Collections.Generic;

namespace TotalCommander.App.Commands;

public class CommandRegistry
{
    private readonly Dictionary<string, ICommandHandler> _handlers = new();

    public void Register(ICommandHandler handler)
    {
        _handlers[handler.CommandId] = handler;
    }

    public ICommandHandler? GetHandler(string commandId)
    {
        return _handlers.GetValueOrDefault(commandId);
    }

    public bool TryExecute(string commandId, CommandContext context)
    {
        var handler = GetHandler(commandId);
        if (handler == null) return false;
        
        if (handler.CanExecute(context))
        {
            handler.Execute(context);
            return true;
        }
        
        return false;
    }

    public IEnumerable<ICommandHandler> GetAllHandlers() => _handlers.Values;
}
