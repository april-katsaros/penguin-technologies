using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the reviews page view
/// </summary>
public partial class ReviewsPageView : UserControl
{
    /// <summary>
    /// Constructor that initializes the reviews page view
    /// </summary>
    public ReviewsPageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Navigates to the view specific review page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ViewSpecificReview(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is ReviewDataTemplate template)
            ViewModelNavigator.Instance.NavigateTo(new ViewSpecificReviewPageViewModel(template));
    }
}