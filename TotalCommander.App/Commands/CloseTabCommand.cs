using System.Windows;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Commands;

public class CloseTabCommand : ICommandHandler
{
    private readonly MainViewModel _mainViewModel;

    public CloseTabCommand(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    string ICommandHandler.CommandId => TabCommandIds.cm_CloseTab;
    public string DisplayName => "Close This Tab";

    public bool CanExecute(CommandContext context)
    {
        var panel = _mainViewModel.ActivePanelWithTabs;
        return panel?.ActiveTab != null && panel.Tabs.Count > 1 && panel.ActiveTab.CanClose;
    }

    public void Execute(CommandContext context)
    {
        var panel = _mainViewModel.ActivePanelWithTabs;
        if (panel?.ActiveTab == null) return;

        if (!panel.ActiveTab.CanClose)
        {
            MessageBox.Show("This tab is locked and cannot be closed.", "Cannot Close Tab",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (panel.Tabs.Count <= 1)
        {
            MessageBox.Show("Cannot close the last remaining tab.", "Cannot Close Tab",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        panel.RemoveTab(panel.ActiveTab);
    }
}
