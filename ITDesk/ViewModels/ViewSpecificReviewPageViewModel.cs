using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.Models;

namespace ITDesk.ViewModels;

public partial class ViewSpecificReviewPageViewModel : ViewModelBase
{
    [ObservableProperty] private ReviewDataTemplate _currentReview;
    [ObservableProperty] private SolidColorBrush _themeTextColour;
    public IBrush BorderColour => ViewModelNavigator.Instance.GetDarkened("Content");

    public ViewSpecificReviewPageViewModel(ReviewDataTemplate currentReview)
    {
        _currentReview = currentReview;
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
        Console.WriteLine(ThemeTextColour.ToString());
    }
}