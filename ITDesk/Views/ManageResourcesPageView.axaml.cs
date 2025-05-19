using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.ResourceClasses;
using ITDesk.ViewModels;
using ITDesk.Models;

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
    /// Gets the selected resource from the data grid and navigates to the view specific resource page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ViewSpecificResource(object? sender, RoutedEventArgs e)
    {
        if (dg.SelectedItems.Count == 0) return;
        Resource selectedResource = (Resource)dg.SelectedItems[0];
        if (sender is Button btn && btn.Name == "ViewResourceBtn")
            ViewModelNavigator.Instance.NavigateTo(new ViewSpecificResourcePageViewModel(selectedResource));
    }
    
    /// <summary>
    /// Navigates to the add resource page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void AddResource(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Name == "AddResourceBtn")
            ViewModelNavigator.Instance.NavigateTo(new AddResourcePageViewModel());
    }

}