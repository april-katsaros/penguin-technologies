using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the view specific review page view
/// </summary>
public partial class ViewSpecificReviewPageView : UserControl
{
    /// <summary>
    /// Constructor that initializes the view specific review page view
    /// </summary>
    public ViewSpecificReviewPageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Navigates to the view reviews page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Back(object sender, RoutedEventArgs e)
    {
        ViewModelNavigator.Instance.GoBack();
    }
}