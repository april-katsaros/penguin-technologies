using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the view mark event as active page view
/// </summary>
public partial class ViewMarkEventAsActivePageView : UserControl
{
    /// <summary>
    /// Constructor that initializes the view mark event as active page view
    /// </summary>
    public ViewMarkEventAsActivePageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Navigates to the view events page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Back(object sender, RoutedEventArgs e)
    {
        ViewModelNavigator.Instance.GoBack();
    }
}