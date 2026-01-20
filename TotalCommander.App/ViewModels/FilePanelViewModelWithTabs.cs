using System.Collections.ObjectModel;
using TotalCommander.App.Models;

namespace TotalCommander.App.ViewModels;

public class FilePanelViewModelWithTabs : ViewModelBase
{
    private FilePanelTabViewModel? _activeTab;
    private bool _isActive;

    public ObservableCollection<FilePanelTabViewModel> Tabs { get; } = new();

    public FilePanelTabViewModel? ActiveTab
    {
        get => _activeTab;
        set
        {
            if (_activeTab != null)
            {
                _activeTab.IsActive = false;
            }

            if (SetProperty(ref _activeTab, value))
            {
                if (_activeTab != null)
                {
                    _activeTab.IsActive = true;
                }
                OnPropertyChanged(nameof(CurrentDirectory));
                OnPropertyChanged(nameof(SelectedItems));
            }
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    // Proxy properties for compatibility with existing code
    public string CurrentDirectory => ActiveTab?.CurrentDirectory ?? string.Empty;
    public ObservableCollection<FileItem> SelectedItems => ActiveTab?.SelectedItems ?? new();
    public FileItem? SelectedItem => ActiveTab?.SelectedItem;

    public FilePanelViewModelWithTabs()
    {
        // Create initial tab
        var initialTab = new FilePanelTabViewModel();
        Tabs.Add(initialTab);
        ActiveTab = initialTab;
    }

    public void AddTab(FilePanelTabViewModel tab)
    {
        Tabs.Add(tab);
        ActiveTab = tab;
    }

    public void RemoveTab(FilePanelTabViewModel tab)
    {
        if (Tabs.Count <= 1 || !tab.CanClose)
            return;

        var index = Tabs.IndexOf(tab);
        Tabs.Remove(tab);

        // Select adjacent tab
        if (ActiveTab == tab)
        {
            ActiveTab = index > 0 ? Tabs[index - 1] : Tabs[0];
        }
    }

    public void DuplicateTab(FilePanelTabViewModel tab)
    {
        if (tab.LockMode == TabLockMode.NavigationAllowed)
            return; // Cannot duplicate partially locked tabs

        var newTab = tab.Clone();
        var index = Tabs.IndexOf(tab);
        Tabs.Insert(index + 1, newTab);
        ActiveTab = newTab;
    }

    public void CloseAllTabs()
    {
        // Keep locked tabs and ensure at least one tab remains
        var tabsToRemove = Tabs.Where(t => t.CanClose).ToList();
        
        if (tabsToRemove.Count == Tabs.Count)
        {
            // Would remove all tabs, keep one
            tabsToRemove = tabsToRemove.Skip(1).ToList();
        }

        foreach (var tab in tabsToRemove)
        {
            Tabs.Remove(tab);
        }

        if (ActiveTab == null || !Tabs.Contains(ActiveTab))
        {
            ActiveTab = Tabs.FirstOrDefault();
        }
    }

    public void CloseDuplicateTabs()
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var tabsToRemove = new List<FilePanelTabViewModel>();

        foreach (var tab in Tabs)
        {
            if (seen.Contains(tab.CurrentDirectory))
            {
                if (tab != ActiveTab && tab.CanClose)
                {
                    tabsToRemove.Add(tab);
                }
            }
            else
            {
                seen.Add(tab.CurrentDirectory);
            }
        }

        foreach (var tab in tabsToRemove)
        {
            Tabs.Remove(tab);
        }
    }

    public void LoadDirectory()
    {
        ActiveTab?.LoadDirectory();
    }

    // Delegation methods for commands
    public void GoToParent() => ActiveTab?.GoToParent();
    public void GoBack() => ActiveTab?.GoBack();
    public void GoForward() => ActiveTab?.GoForward();
    public void ToggleSelection(FileItem item) => ActiveTab?.ToggleSelection(item);
    public void SelectAll() => ActiveTab?.SelectAll();
    public void UnselectAll() => ActiveTab?.UnselectAll();
    public void NavigateTo(string path) => ActiveTab?.NavigateTo(path);
    
    // Compatibility properties
    public bool CanGoBack => ActiveTab?.CanGoBack ?? false;
    public bool CanGoForward => ActiveTab?.CanGoForward ?? false;
    public bool CanGoToParent => ActiveTab?.CanGoToParent ?? false;
}
