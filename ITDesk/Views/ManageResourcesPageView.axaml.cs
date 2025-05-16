using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.ResourceClasses;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Tin Tran
/// Class that handles the code behind the manage resources page view
/// </summary>
public partial class ManageResourcesPageView : UserControl
{
    /// <summary>
    /// Initializes the manage resources page view
    /// </summary>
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
        vm.SetSelectedResourceData();
        vm.IsViewingSpecificResource = true;
    }

}