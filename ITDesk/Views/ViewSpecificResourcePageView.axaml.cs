using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Tin Tran
/// Class that handles the code behind the view specific resource page view
/// </summary>
public partial class ViewSpecificResourcePageView : UserControl
{
    /// <summary>
    /// Initializes the view specific resource page view
    /// </summary>
    public ViewSpecificResourcePageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Navigates to the manage resources page view
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GoBackToManageResources(object sender, RoutedEventArgs e)
    {
        ViewModelNavigator.Instance.NavigateTo(new ManageResourcesPageViewModel());
    }

}