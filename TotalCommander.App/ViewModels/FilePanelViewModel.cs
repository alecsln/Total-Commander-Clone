using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using TotalCommander.App.Models;
using TotalCommander.App.Services;

namespace TotalCommander.App.ViewModels;

public class FilePanelViewModel : ViewModelBase
{
    private string _currentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    private FileItem? _selectedItem;
    private bool _isActive;
    private readonly NavigationHistoryService _history = new();

    public ObservableCollection<FileItem> Items { get; } = new();
    public ObservableCollection<FileItem> SelectedItems { get; } = new();

    public string CurrentDirectory
    {
        get => _currentDirectory;
        set
        {
            if (SetProperty(ref _currentDirectory, value))
            {
                _history.CurrentPath = value;
                LoadDirectory();
                OnPropertyChanged(nameof(CanGoBack));
                OnPropertyChanged(nameof(CanGoForward));
            }
        }
    }

    public FileItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                OnPropertyChanged(nameof(CanGoToParent));
            }
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public bool CanGoBack => _history.CanGoBack;
    public bool CanGoForward => _history.CanGoForward;
    public bool CanGoToParent => !string.IsNullOrEmpty(CurrentDirectory) && 
                                  CurrentDirectory != Path.GetPathRoot(CurrentDirectory);

    public FilePanelViewModel()
    {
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
            // Add parent directory if not at root
            if (CanGoToParent)
            {
                Items.Add(FileItem.CreateParentDirectory(CurrentDirectory));
            }

            // Add directories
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
                catch { /* Skip inaccessible directories */ }
            }

            // Add files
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
                catch { /* Skip inaccessible files */ }
            }
        }
        catch (Exception ex)
        {
            // Handle error - could show message box or log
            System.Diagnostics.Debug.WriteLine($"Error loading directory: {ex.Message}");
        }
    }

    public void GoToParent()
    {
        if (!CanGoToParent) return;
        
        var parent = Directory.GetParent(CurrentDirectory);
        if (parent != null)
        {
            CurrentDirectory = parent.FullName;
        }
    }

    public void GoBack()
    {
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
}
