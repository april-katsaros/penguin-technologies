using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the view events page view
/// </summary>
public partial class ViewEventsPageView : UserControl
{
    /// <summary>
    /// Initializes the view events page view
    /// </summary>
    public ViewEventsPageView()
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
            ViewModelNavigator.Instance.NavigateTo(new ViewSpecificEventPageViewModel(template));
    }

    /// <summary>
    /// Navigates to the view mark event as active page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void MarkActiveSetup(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is EventDataTemplate template)
            ViewModelNavigator.Instance.NavigateTo(new ViewMarkEventAsActivePageViewModel(template));
    }
}