using System.Windows.Input;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class WpfCommandAdapter : ICommand
{
    private readonly string _commandId;
    private readonly MainViewModel _mainViewModel;

    public WpfCommandAdapter(string commandId, MainViewModel mainViewModel)
    {
        _commandId = commandId;
        _mainViewModel = mainViewModel;
    }

    public event EventHandler? CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }

    public bool CanExecute(object? parameter)
    {
        var context = CreateContext(parameter);
        return _mainViewModel.CommandRegistry.GetHandler(_commandId)?.CanExecute(context) ?? false;
    }

    public void Execute(object? parameter)
    {
        var context = CreateContext(parameter);
        _mainViewModel.CommandRegistry.TryExecute(_commandId, context);
    }

    private CommandContext CreateContext(object? parameter)
    {
        var activePanel = _mainViewModel.ActivePanel;
        var inactivePanel = _mainViewModel.InactivePanel;
        
        return new CommandContext
        {
            SourcePath = activePanel?.CurrentDirectory,
            TargetPath = inactivePanel?.CurrentDirectory,
            SelectedPaths = activePanel?.SelectedItems.Select(i => i.FullPath).ToList() ?? new(),
            Parameter = parameter
        };
    }
}
