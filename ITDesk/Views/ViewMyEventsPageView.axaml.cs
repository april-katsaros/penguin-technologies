using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the view my events page view
/// </summary>
public partial class ViewMyEventsPageView : UserControl
{
    /// <summary>
    /// Constructor that initializes the view my events page view
    /// </summary>
    public ViewMyEventsPageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Navigates to the view specific event page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ViewSpecificEvent(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is EventDataTemplate template)
        {
            ViewModelNavigator.Instance.NavigateTo(new ViewSpecificEventPageViewModel(template));
        }
    }

    /// <summary>
    /// Refreshes the page by navigating to a new instance of the view my events page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Refresh(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
            ViewModelNavigator.Instance.NavigateTo(new ViewMyEventsPageViewModel());
    }
}