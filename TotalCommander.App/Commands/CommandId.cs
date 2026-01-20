namespace TotalCommander.App.Commands;

public static class CommandId
{
    // File operations
    public const string cm_Copy = "cm_Copy";
    public const string cm_Move = "cm_Move";
    public const string cm_Delete = "cm_Delete";
    public const string cm_Rename = "cm_Rename";
    public const string cm_MkDir = "cm_MkDir";
    
    // Navigation
    public const string cm_ChangeDir = "cm_ChangeDir";
    public const string cm_GoToParent = "cm_GoToParent";
    public const string cm_GoToRoot = "cm_GoToRoot";
    public const string cm_GoToPreviousDir = "cm_GoToPreviousDir";
    public const string cm_GoToNextDir = "cm_GoToNextDir";
    
    // Selection
    public const string cm_Select = "cm_Select";
    public const string cm_Unselect = "cm_Unselect";
    public const string cm_SelectAll = "cm_SelectAll";
    public const string cm_UnselectAll = "cm_UnselectAll";
    
    // Panel switching
    public const string cm_SwitchPanels = "cm_SwitchPanels";
    
    // View
    public const string cm_QuickView = "cm_QuickView";
    
    // Multi-rename (Phase 2)
    public const string cm_MultiRename = "cm_MultiRename";
    
    // Help
    public const string cm_Help = "cm_Help";
    public const string cm_About = "cm_About";
}
