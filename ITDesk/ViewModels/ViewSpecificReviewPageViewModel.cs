using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.Models;

namespace ITDesk.ViewModels;

public partial class ViewSpecificReviewPageViewModel : ViewModelBase
{
    [ObservableProperty] private ReviewDataTemplate _currentReview;
    public IBrush BorderColour => ViewModelNavigator.Instance.GetDarkened("Content");

    public ViewSpecificReviewPageViewModel(ReviewDataTemplate currentReview)
    {
        _currentReview = currentReview;
    }
}