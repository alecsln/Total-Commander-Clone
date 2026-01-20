using System.IO;
using System.Windows.Input;
using TotalCommander.App.Commands;
using TotalCommander.App.FileOperations;
using TotalCommander.App.Services;
using Commands = TotalCommander.App.Commands;

namespace TotalCommander.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    private FilePanelViewModelWithTabs _leftPanel = null!;
    private FilePanelViewModelWithTabs _rightPanel = null!;
    private FilePanelViewModelWithTabs _activePanel = null!;
    private CommandLineViewModel _commandLine = null!;

    public FilePanelViewModelWithTabs LeftPanel
    {
        get => _leftPanel;
        set => SetProperty(ref _leftPanel, value);
    }

    public FilePanelViewModelWithTabs RightPanel
    {
        get => _rightPanel;
        set => SetProperty(ref _rightPanel, value);
    }

    public FilePanelViewModelWithTabs ActivePanel
    {
        get => _activePanel;
        private set
        {
            if (SetProperty(ref _activePanel, value))
            {
                LeftPanel.IsActive = value == LeftPanel;
                RightPanel.IsActive = value == RightPanel;
            }
        }
    }

    public FilePanelViewModelWithTabs InactivePanel => ActivePanel == LeftPanel ? RightPanel : LeftPanel;

    // Legacy compatibility properties (for commands that still reference old names)
    public FilePanelViewModelWithTabs ActivePanelWithTabs => ActivePanel;
    public FilePanelViewModelWithTabs InactivePanelWithTabs => InactivePanel;

    public CommandLineViewModel CommandLine
    {
        get => _commandLine;
        set => SetProperty(ref _commandLine, value);
    }

    public CommandRegistry CommandRegistry { get; } = new();
    public KeybindingService KeybindingService { get; }
    public FileOperationQueue OperationQueue { get; } = new();
    public IFileOperationService FileOperationService { get; } = new FileOperationService();
    public ISessionStateService SessionStateService { get; } = new SessionStateService();

    public MainViewModel()
    {
        // Initialize tab-based panel view models (primary)
        LeftPanel = new FilePanelViewModelWithTabs();
        RightPanel = new FilePanelViewModelWithTabs();
        ActivePanel = LeftPanel;
        
        CommandLine = new CommandLineViewModel();
        KeybindingService = new KeybindingService();
        
        RegisterCommands();
    }

    private void RegisterCommands()
    {
        // Panel commands
        CommandRegistry.Register(new SwitchPanelsCommand(this));
        CommandRegistry.Register(new GoToParentCommand(this));
        CommandRegistry.Register(new SelectCommand(this));
        CommandRegistry.Register(new SelectAllCommand(this));
        CommandRegistry.Register(new UnselectAllCommand(this));
        CommandRegistry.Register(new GoToPreviousDirCommand(this));
        CommandRegistry.Register(new GoToNextDirCommand(this));
        
        // File operation commands
        CommandRegistry.Register(new CopyCommand(this));
        CommandRegistry.Register(new MoveCommand(this));
        CommandRegistry.Register(new DeleteCommand(this));
        CommandRegistry.Register(new MkDirCommand(this));
        
        // Tab commands
        CommandRegistry.Register(new DuplicateTabCommand(this));
        CommandRegistry.Register(new CloseTabCommand(this));
        CommandRegistry.Register(new CloseAllTabsCommand(this));
        CommandRegistry.Register(new CloseDuplicateTabsCommand(this));
        CommandRegistry.Register(new RenameTabCommand(this));
        CommandRegistry.Register(new NextTabCommand(this));
        CommandRegistry.Register(new PreviousTabCommand(this));
    }

    public void SwitchActivePanel()
    {
        ActivePanel = ActivePanel == LeftPanel ? RightPanel : LeftPanel;
    }

    public void NextTab()
    {
        var panel = ActivePanel;
        if (panel.Tabs.Count <= 1) return;

        var currentIndex = panel.Tabs.IndexOf(panel.ActiveTab!);
        var nextIndex = (currentIndex + 1) % panel.Tabs.Count;
        panel.ActiveTab = panel.Tabs[nextIndex];
    }

    public void PreviousTab()
    {
        var panel = ActivePanel;
        if (panel.Tabs.Count <= 1) return;

        var currentIndex = panel.Tabs.IndexOf(panel.ActiveTab!);
        var prevIndex = currentIndex - 1;
        if (prevIndex < 0) prevIndex = panel.Tabs.Count - 1;
        panel.ActiveTab = panel.Tabs[prevIndex];
    }

    public ICommand GetCommand(string commandId) => new WpfCommandAdapter(commandId, this);

    // Expose common commands as properties for XAML binding
    public ICommand CopyCommand => GetCommand(Commands.CommandId.cm_Copy);
    public ICommand MoveCommand => GetCommand(Commands.CommandId.cm_Move);
    public ICommand DeleteCommand => GetCommand(Commands.CommandId.cm_Delete);
    public ICommand MkDirCommand => GetCommand(Commands.CommandId.cm_MkDir);
    public ICommand SelectAllCommand => GetCommand(Commands.CommandId.cm_SelectAll);
    public ICommand UnselectAllCommand => GetCommand(Commands.CommandId.cm_UnselectAll);
    public ICommand SelectCommand => GetCommand(Commands.CommandId.cm_Select);
    public ICommand SwitchPanelsCommand => GetCommand(Commands.CommandId.cm_SwitchPanels);
    public ICommand QuickViewCommand => GetCommand(Commands.CommandId.cm_QuickView);
    public ICommand MultiRenameCommand => GetCommand(Commands.CommandId.cm_MultiRename);
    public ICommand HelpCommand => GetCommand(Commands.CommandId.cm_Help);
    public ICommand AboutCommand => GetCommand(Commands.CommandId.cm_About);

    public async Task LoadSessionStateAsync()
    {
        var state = await SessionStateService.LoadAsync();
        if (state == null)
            return;

        // Restore left panel tabs
        if (state.LeftPanelTabs != null && state.LeftPanelTabs.Count > 0)
        {
            LeftPanel.Tabs.Clear();
            foreach (var tabState in state.LeftPanelTabs)
            {
                var tab = new FilePanelTabViewModel(tabState.Directory)
                {
                    CustomTabTitle = tabState.CustomTitle,
                    LockMode = tabState.LockMode
                };
                LeftPanel.Tabs.Add(tab);
            }
            LeftPanel.ActiveTab = LeftPanel.Tabs[Math.Min(state.LeftPanelActiveTabIndex, LeftPanel.Tabs.Count - 1)];
        }
        else if (!string.IsNullOrEmpty(state.LeftPanelPath) && Directory.Exists(state.LeftPanelPath))
        {
            // Legacy: single directory
            LeftPanel.Tabs.Clear();
            LeftPanel.Tabs.Add(new FilePanelTabViewModel(state.LeftPanelPath));
            LeftPanel.ActiveTab = LeftPanel.Tabs[0];
        }

        // Restore right panel tabs
        if (state.RightPanelTabs != null && state.RightPanelTabs.Count > 0)
        {
            RightPanel.Tabs.Clear();
            foreach (var tabState in state.RightPanelTabs)
            {
                var tab = new FilePanelTabViewModel(tabState.Directory)
                {
                    CustomTabTitle = tabState.CustomTitle,
                    LockMode = tabState.LockMode
                };
                RightPanel.Tabs.Add(tab);
            }
            RightPanel.ActiveTab = RightPanel.Tabs[Math.Min(state.RightPanelActiveTabIndex, RightPanel.Tabs.Count - 1)];
        }
        else if (!string.IsNullOrEmpty(state.RightPanelPath) && Directory.Exists(state.RightPanelPath))
        {
            // Legacy: single directory
            RightPanel.Tabs.Clear();
            RightPanel.Tabs.Add(new FilePanelTabViewModel(state.RightPanelPath));
            RightPanel.ActiveTab = RightPanel.Tabs[0];
        }

        // Restore active panel
        if (state.ActivePanel == "Right")
        {
            ActivePanel = RightPanel;
        }
        else
        {
            ActivePanel = LeftPanel;
        }
    }

    public async Task SaveSessionStateAsync()
    {
        var state = new AppSessionState
        {
            LeftPanelPath = LeftPanel.ActiveTab?.CurrentDirectory ?? string.Empty,
            RightPanelPath = RightPanel.ActiveTab?.CurrentDirectory ?? string.Empty,
            ActivePanel = ActivePanel == LeftPanel ? "Left" : "Right",
            LeftPanelTabs = LeftPanel.Tabs.Select(t => new TabState
            {
                Directory = t.CurrentDirectory,
                CustomTitle = t.CustomTabTitle,
                LockMode = t.LockMode
            }).ToList(),
            RightPanelTabs = RightPanel.Tabs.Select(t => new TabState
            {
                Directory = t.CurrentDirectory,
                CustomTitle = t.CustomTabTitle,
                LockMode = t.LockMode
            }).ToList(),
            LeftPanelActiveTabIndex = LeftPanel.Tabs.IndexOf(LeftPanel.ActiveTab!),
            RightPanelActiveTabIndex = RightPanel.Tabs.IndexOf(RightPanel.ActiveTab!)
        };

        await SessionStateService.SaveAsync(state);
    }
}
