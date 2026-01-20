using System.Collections.ObjectModel;
using System.IO;
using TotalCommander.App.Models;
using TotalCommander.App.Services;

namespace TotalCommander.App.ViewModels;

public class FilePanelTabViewModel : ViewModelBase
{
    private string _currentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    private FileItem? _selectedItem;
    private string? _customTabTitle;
    private bool _isLocked;
    private TabLockMode _lockMode = TabLockMode.None;
    private bool _isActive;
    private readonly NavigationHistoryService _history = new();

    public ObservableCollection<FileItem> Items { get; } = new();
    public ObservableCollection<FileItem> SelectedItems { get; } = new();

    public string CurrentDirectory
    {
        get => _currentDirectory;
        set
        {
            // Check if navigation is locked
            if (IsNavigationLocked)
                return;

            if (SetProperty(ref _currentDirectory, value))
            {
                _history.CurrentPath = value;
                LoadDirectory();
                OnPropertyChanged(nameof(CanGoBack));
                OnPropertyChanged(nameof(CanGoForward));
                OnPropertyChanged(nameof(TabTitle));
            }
        }
    }

    public FileItem? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    public string? CustomTabTitle
    {
        get => _customTabTitle;
        set
        {
            if (SetProperty(ref _customTabTitle, value))
            {
                OnPropertyChanged(nameof(TabTitle));
            }
        }
    }

    public string TabTitle => CustomTabTitle ?? Path.GetFileName(CurrentDirectory) ?? CurrentDirectory;

    public bool IsLocked
    {
        get => _isLocked;
        set
        {
            if (SetProperty(ref _isLocked, value))
            {
                OnPropertyChanged(nameof(IsNavigationLocked));
                OnPropertyChanged(nameof(CanClose));
            }
        }
    }

    public TabLockMode LockMode
    {
        get => _lockMode;
        set
        {
            if (SetProperty(ref _lockMode, value))
            {
                IsLocked = value != TabLockMode.None;
                OnPropertyChanged(nameof(IsNavigationLocked));
                OnPropertyChanged(nameof(CanClose));
            }
        }
    }

    public bool IsNavigationLocked => LockMode == TabLockMode.FullyLocked;
    public bool CanClose => LockMode != TabLockMode.FullyLocked && LockMode != TabLockMode.NavigationAllowed;

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public bool CanGoBack => _history.CanGoBack;
    public bool CanGoForward => _history.CanGoForward;
    public bool CanGoToParent => !string.IsNullOrEmpty(CurrentDirectory) && 
                                  CurrentDirectory != Path.GetPathRoot(CurrentDirectory);

    public FilePanelTabViewModel()
    {
        LoadDirectory();
    }

    public FilePanelTabViewModel(string directory)
    {
        _currentDirectory = directory;
        _history.CurrentPath = directory;
        LoadDirectory();
    }

    public void LoadDirectory()
    {
        Items.Clear();
        SelectedItems.Clear();
        SelectedItem = null;

        if (!Directory.Exists(CurrentDirectory))
        {
            CurrentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return;
        }

        try
        {
            if (CanGoToParent)
            {
                Items.Add(FileItem.CreateParentDirectory(CurrentDirectory));
            }

            foreach (var dir in Directory.GetDirectories(CurrentDirectory))
            {
                try
                {
                    var dirInfo = new DirectoryInfo(dir);
                    Items.Add(new FileItem
                    {
                        Name = dirInfo.Name,
                        FullPath = dirInfo.FullName,
                        IsDirectory = true,
                        LastWriteTime = dirInfo.LastWriteTime,
                        Attributes = dirInfo.Attributes
                    });
                }
                catch { }
            }

            foreach (var file in Directory.GetFiles(CurrentDirectory))
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    Items.Add(new FileItem
                    {
                        Name = fileInfo.Name,
                        FullPath = fileInfo.FullName,
                        IsDirectory = false,
                        Size = fileInfo.Length,
                        LastWriteTime = fileInfo.LastWriteTime,
                        Attributes = fileInfo.Attributes
                    });
                }
                catch { }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading directory: {ex.Message}");
        }
    }

    public void GoToParent()
    {
        if (!CanGoToParent || IsNavigationLocked) return;
        
        var parent = Directory.GetParent(CurrentDirectory);
        if (parent != null)
        {
            CurrentDirectory = parent.FullName;
        }
    }

    public void GoBack()
    {
        if (IsNavigationLocked) return;

        var path = _history.GoBack();
        if (path != null)
        {
            _currentDirectory = path;
            LoadDirectory();
            OnPropertyChanged(nameof(CurrentDirectory));
            OnPropertyChanged(nameof(CanGoBack));
            OnPropertyChanged(nameof(CanGoForward));
        }
    }

    public void GoForward()
    {
        if (IsNavigationLocked) return;

        var path = _history.GoForward();
        if (path != null)
        {
            _currentDirectory = path;
            LoadDirectory();
            OnPropertyChanged(nameof(CurrentDirectory));
            OnPropertyChanged(nameof(CanGoBack));
            OnPropertyChanged(nameof(CanGoForward));
        }
    }

    public void NavigateTo(string path)
    {
        if (IsNavigationLocked) return;

        if (Directory.Exists(path))
        {
            CurrentDirectory = path;
        }
        else if (File.Exists(path))
        {
            CurrentDirectory = Path.GetDirectoryName(path) ?? CurrentDirectory;
        }
    }

    public void ToggleSelection(FileItem item)
    {
        if (item.IsSelected)
        {
            item.IsSelected = false;
            SelectedItems.Remove(item);
        }
        else
        {
            item.IsSelected = true;
            if (!SelectedItems.Contains(item))
            {
                SelectedItems.Add(item);
            }
        }
    }

    public void SelectAll()
    {
        foreach (var item in Items.Where(i => !i.IsParentDirectory))
        {
            if (!item.IsSelected)
            {
                item.IsSelected = true;
                if (!SelectedItems.Contains(item))
                {
                    SelectedItems.Add(item);
                }
            }
        }
    }

    public void UnselectAll()
    {
        foreach (var item in Items)
        {
            item.IsSelected = false;
        }
        SelectedItems.Clear();
    }

    public FilePanelTabViewModel Clone()
    {
        return new FilePanelTabViewModel(CurrentDirectory)
        {
            CustomTabTitle = CustomTabTitle,
            LockMode = LockMode
        };
    }
}
