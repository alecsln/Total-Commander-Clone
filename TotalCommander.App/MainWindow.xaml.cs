using System.Windows;
using System.Windows.Input;
using TotalCommander.App.Commands;
using TotalCommander.App.FileOperations;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App;

public partial class MainWindow : Window
{
    private MainViewModel ViewModel => (MainViewModel)DataContext;
    private Views.ProgressDialog? _currentProgressDialog;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        ViewModel.OperationQueue.ProgressUpdated += OperationQueue_ProgressUpdated;
        ViewModel.OperationQueue.OperationCompleted += OperationQueue_OperationCompleted;
        
        // Restore session state
        await ViewModel.LoadSessionStateAsync();
    }

    private async void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        // Save session state (fire-and-forget safe)
        _ = ViewModel.SaveSessionStateAsync();
    }

    private void OperationQueue_ProgressUpdated(object? sender, FileOperationProgress progress)
    {
        Dispatcher.Invoke(() =>
        {
            if (_currentProgressDialog == null && !progress.IsCompleted)
            {
                _currentProgressDialog = new Views.ProgressDialog();
                _currentProgressDialog.Owner = this;
                _currentProgressDialog.Closed += (s, e) => { _currentProgressDialog = null; };
                _currentProgressDialog.CancelRequested += (s, e) => { ViewModel.OperationQueue.CancelCurrent(); };
                _currentProgressDialog.Show();
            }

            _currentProgressDialog?.UpdateProgress(progress);
        });
    }

    private void OperationQueue_OperationCompleted(object? sender, FileOperationResult result)
    {
        Dispatcher.Invoke(() =>
        {
            if (result.Success)
            {
                // Refresh panels after successful operation
                ViewModel.LeftPanel.LoadDirectory();
                ViewModel.RightPanel.LoadDirectory();
            }
            
            // Dialog will close when user clicks Close button
            // Progress dialog shows completion state
        });
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        var modifiers = Keyboard.Modifiers;
        var commandId = ViewModel.KeybindingService.GetCommandId(e.Key, modifiers);
        
        if (commandId != null)
        {
            var context = new CommandContext
            {
                SourcePath = ViewModel.ActivePanel.CurrentDirectory,
                TargetPath = ViewModel.InactivePanel.CurrentDirectory,
                SelectedPaths = ViewModel.ActivePanel.SelectedItems.Select(i => i.FullPath).ToList()
            };

            if (e.Key == Key.Insert && ViewModel.ActivePanel.SelectedItem != null)
            {
                context.Parameter = ViewModel.ActivePanel.SelectedItem;
            }

            if (ViewModel.CommandRegistry.TryExecute(commandId, context))
            {
                e.Handled = true;
            }
        }
    }

    private void CommandLine_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                ViewModel.CommandLine.InsertCurrentFileName(ViewModel.ActivePanel);
                e.Handled = true;
            }
            else if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
            {
                ViewModel.CommandLine.InsertFullPath(ViewModel.ActivePanel);
                e.Handled = true;
            }
            else
            {
                ViewModel.CommandLine.Execute(ViewModel.ActivePanel);
                e.Handled = true;
            }
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}