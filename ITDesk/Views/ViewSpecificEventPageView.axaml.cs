using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the view specific event page view
/// </summary>
public partial class ViewSpecificEventPageView : UserControl
{
    /// <summary>
    /// Constructor that initializes the view specific event page view
    /// </summary>
    public ViewSpecificEventPageView()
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