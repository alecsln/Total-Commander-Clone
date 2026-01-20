using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Input;
using TotalCommander.App.Commands;
using TabCmds = TotalCommander.App.Commands.TabCommandIds;

namespace TotalCommander.App.Services;

public class KeybindingService
{
    private readonly Dictionary<KeyBinding, string> _keyBindings = new();
    private readonly string _configPath;

    public KeybindingService(string configPath = "wincmd.ini")
    {
        _configPath = configPath;
        LoadKeybindings();
    }

    public void LoadKeybindings()
    {
        _keyBindings.Clear();

        if (!File.Exists(_configPath))
        {
            LoadDefaultKeybindings();
            return;
        }

        try
        {
            var lines = File.ReadAllLines(_configPath);
            var inShortcuts = false;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                
                if (trimmed == "[Shortcuts]")
                {
                    inShortcuts = true;
                    continue;
                }

                if (inShortcuts && trimmed.StartsWith("["))
                {
                    break; // New section
                }

                if (inShortcuts && !string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith(";"))
                {
                    ParseKeybinding(trimmed);
                }
            }
        }
        catch
        {
            LoadDefaultKeybindings();
        }
    }

    private void ParseKeybinding(string line)
    {
        // Format: CommandId=Key
        // Example: cm_Copy=F5
        // Example: cm_Move=Ctrl+F6
        var parts = line.Split('=', 2);
        if (parts.Length != 2) return;

        var commandId = parts[0].Trim();
        var keyStr = parts[1].Trim();

        var keyBinding = ParseKey(keyStr);
        if (keyBinding != null)
        {
            _keyBindings[keyBinding] = commandId;
        }
    }

    private KeyBinding? ParseKey(string keyStr)
    {
        var parts = keyStr.Split('+');
        ModifierKeys modifiers = ModifierKeys.None;
        Key key = Key.None;

        foreach (var part in parts.Select(p => p.Trim()))
        {
            var upper = part.ToUpperInvariant();
            
            if (upper == "CTRL" || upper == "CONTROL")
            {
                modifiers |= ModifierKeys.Control;
            }
            else if (upper == "ALT")
            {
                modifiers |= ModifierKeys.Alt;
            }
            else if (upper == "SHIFT")
            {
                modifiers |= ModifierKeys.Shift;
            }
            else if (upper.StartsWith("F") && int.TryParse(upper.Substring(1), out var fNum) && fNum >= 1 && fNum <= 12)
            {
                key = (Key)((int)Key.F1 + fNum - 1);
            }
            else if (Enum.TryParse<Key>(upper, true, out var parsedKey))
            {
                key = parsedKey;
            }
        }

        return key != Key.None ? new KeyBinding(key, modifiers) : null;
    }

    private void LoadDefaultKeybindings()
    {
        // Panel navigation
        _keyBindings[new KeyBinding(Key.Tab, ModifierKeys.None)] = CommandId.cm_SwitchPanels;
        _keyBindings[new KeyBinding(Key.Insert, ModifierKeys.None)] = CommandId.cm_Select;
        _keyBindings[new KeyBinding(Key.Back, ModifierKeys.None)] = CommandId.cm_GoToParent;
        _keyBindings[new KeyBinding(Key.Left, ModifierKeys.Alt)] = CommandId.cm_GoToPreviousDir;
        _keyBindings[new KeyBinding(Key.Right, ModifierKeys.Alt)] = CommandId.cm_GoToNextDir;
        _keyBindings[new KeyBinding(Key.A, ModifierKeys.Control)] = CommandId.cm_SelectAll;
        
        // File operations
        _keyBindings[new KeyBinding(Key.F5, ModifierKeys.None)] = CommandId.cm_Copy;
        _keyBindings[new KeyBinding(Key.F6, ModifierKeys.None)] = CommandId.cm_Move;
        _keyBindings[new KeyBinding(Key.F7, ModifierKeys.None)] = CommandId.cm_MkDir;
        _keyBindings[new KeyBinding(Key.F8, ModifierKeys.None)] = CommandId.cm_Delete;
        _keyBindings[new KeyBinding(Key.Delete, ModifierKeys.None)] = CommandId.cm_Delete;
        _keyBindings[new KeyBinding(Key.M, ModifierKeys.Control)] = CommandId.cm_MultiRename;
        
        // Tab management
        _keyBindings[new KeyBinding(Key.T, ModifierKeys.Control)] = TabCmds.cm_DuplicateTab;
        _keyBindings[new KeyBinding(Key.W, ModifierKeys.Control)] = TabCmds.cm_CloseTab;
        _keyBindings[new KeyBinding(Key.W, ModifierKeys.Control | ModifierKeys.Shift)] = TabCmds.cm_CloseAllTabs;
        _keyBindings[new KeyBinding(Key.Tab, ModifierKeys.Control)] = TabCmds.cm_NextTab;
        _keyBindings[new KeyBinding(Key.Tab, ModifierKeys.Control | ModifierKeys.Shift)] = TabCmds.cm_PreviousTab;
    }

    public string? GetCommandId(Key key, ModifierKeys modifiers)
    {
        var binding = new KeyBinding(key, modifiers);
        return _keyBindings.GetValueOrDefault(binding);
    }

    public void Reload()
    {
        LoadKeybindings();
    }

    private record KeyBinding(Key Key, ModifierKeys Modifiers);
}
