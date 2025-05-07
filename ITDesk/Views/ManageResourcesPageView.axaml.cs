using System.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ITDesk.ResourceClasses;
using ITDesk.ViewModels;

namespace ITDesk.Views;

public partial class ManageResourcesPageView : UserControl
{
    public ManageResourcesPageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Gets the selected resource from the data grid
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ViewSpecificResource(object? sender, RoutedEventArgs e)
    {
        if (dg.SelectedItems.Count == 0) return;
        Resource selectedResource = (Resource)dg.SelectedItems[0];
        ManageResourcesPageViewModel vm = DataContext as ManageResourcesPageViewModel;
        vm.SelectedResource = selectedResource;
        vm.ResourceStr = selectedResource.ToString();
        vm.IsViewingSpecificResource = true;
    }   
}