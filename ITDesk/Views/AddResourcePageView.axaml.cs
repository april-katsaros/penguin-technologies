using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Tin Tran
/// Class that handles the code behind the add resource page view
/// </summary>
public partial class AddResourcePageView : UserControl
{
    /// <summary>
    /// Initializes the add resource page view
    /// </summary>
    public AddResourcePageView()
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