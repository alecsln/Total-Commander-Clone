using TotalCommander.App.Models;

namespace TotalCommander.App.Services;

public class TabState
{
    public string Directory { get; set; } = string.Empty;
    public string? CustomTitle { get; set; }
    public TabLockMode LockMode { get; set; } = TabLockMode.None;
}

public class AppSessionState
{
    public string LeftPanelPath { get; set; } = string.Empty;
    public string RightPanelPath { get; set; } = string.Empty;
    public string ActivePanel { get; set; } = "Left"; // "Left" or "Right"
    public List<string> LeftPanelHistory { get; set; } = new();
    public List<string> RightPanelHistory { get; set; } = new();
    
    // Tab support
    public List<TabState> LeftPanelTabs { get; set; } = new();
    public List<TabState> RightPanelTabs { get; set; } = new();
    public int LeftPanelActiveTabIndex { get; set; }
    public int RightPanelActiveTabIndex { get; set; }
}
