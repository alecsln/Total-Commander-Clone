using System.Windows;
using System.Windows.Controls;
using TotalCommander.App.Models;

namespace TotalCommander.App.Views;

public partial class RenameTabDialog : Window
{
    public string NewTabTitle { get; private set; } = string.Empty;
    public TabLockMode SelectedLockMode { get; private set; }

    public RenameTabDialog(string currentTitle, TabLockMode currentLockMode)
    {
        InitializeComponent();
        TitleTextBox.Text = currentTitle;
        
        // Set lock mode
        foreach (ComboBoxItem item in LockModeComboBox.Items)
        {
            if (item.Tag?.ToString() == currentLockMode.ToString())
            {
                LockModeComboBox.SelectedItem = item;
                break;
            }
        }

        if (LockModeComboBox.SelectedItem == null)
        {
            LockModeComboBox.SelectedIndex = 0;
        }

        TitleTextBox.SelectAll();
        TitleTextBox.Focus();
    }

    private void OK_Click(object sender, RoutedEventArgs e)
    {
        NewTabTitle = TitleTextBox.Text;
        
        if (LockModeComboBox.SelectedItem is ComboBoxItem item)
        {
            SelectedLockMode = item.Tag?.ToString() switch
            {
                "FullyLocked" => TabLockMode.FullyLocked,
                "NavigationAllowed" => TabLockMode.NavigationAllowed,
                _ => TabLockMode.None
            };
        }

        DialogResult = true;
        Close();
    }
}
