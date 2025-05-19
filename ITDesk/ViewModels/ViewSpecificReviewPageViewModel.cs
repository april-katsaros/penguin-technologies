using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.Models;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the view specific review page
/// </summary>
public partial class ViewSpecificReviewPageViewModel : ViewModelBase
{
    [ObservableProperty] private ReviewDataTemplate _currentReview;
    [ObservableProperty] private SolidColorBrush _themeTextColour;
    public IBrush BorderColour => ViewModelNavigator.Instance.GetDarkened("Content");

    /// <summary>
    /// Constructor for the view specific review page view model
    /// Initializes the theme text colour and sets the current review
    /// </summary>
    /// <param name="currentReview">The review that is being viewed</param>
    public ViewSpecificReviewPageViewModel(ReviewDataTemplate currentReview)
    {
        _currentReview = currentReview;
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }
}