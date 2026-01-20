using System.Collections.Generic;

namespace TotalCommander.App.Services;

public class NavigationHistoryService
{
    private readonly Stack<string> _backStack = new();
    private readonly Stack<string> _forwardStack = new();
    private string? _currentPath;

    public string? CurrentPath
    {
        get => _currentPath;
        set
        {
            if (_currentPath != null && _currentPath != value)
            {
                _backStack.Push(_currentPath);
                _forwardStack.Clear();
            }
            _currentPath = value;
        }
    }

    public bool CanGoBack => _backStack.Count > 0;
    public bool CanGoForward => _forwardStack.Count > 0;

    public string? GoBack()
    {
        if (!CanGoBack) return null;
        
        if (_currentPath != null)
        {
            _forwardStack.Push(_currentPath);
        }
        
        _currentPath = _backStack.Pop();
        return _currentPath;
    }

    public string? GoForward()
    {
        if (!CanGoForward) return null;
        
        if (_currentPath != null)
        {
            _backStack.Push(_currentPath);
        }
        
        _currentPath = _forwardStack.Pop();
        return _currentPath;
    }

    public void Clear()
    {
        _backStack.Clear();
        _forwardStack.Clear();
    }
}
