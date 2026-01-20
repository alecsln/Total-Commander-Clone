using System.Windows.Controls;
using System.Windows.Input;
using TotalCommander.App.Models;
using TotalCommander.App.ViewModels;

namespace TotalCommander.App.Views;

public partial class FilePanelView : UserControl
{
    public FilePanelView()
    {
        InitializeComponent();
        Loaded += FilePanelView_Loaded;
    }

    private void FilePanelView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (FindName("FileListView") is ListView listView)
        {
            listView.MouseDoubleClick += ListView_MouseDoubleClick;
        }
    }

    private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is FilePanelViewModel viewModel && sender is ListView listView)
        {
            if (listView.SelectedItem is FileItem item)
            {
                if (item.IsDirectory)
                {
                    if (item.IsParentDirectory)
                    {
                        viewModel.GoToParent();
                    }
                    else
                    {
                        viewModel.NavigateTo(item.FullPath);
                    }
                }
            }
        }
    }
}
