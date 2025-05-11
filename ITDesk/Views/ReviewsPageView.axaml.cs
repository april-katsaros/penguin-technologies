using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

public partial class ReviewsPageView : UserControl
{
    public ReviewsPageView()
    {
        InitializeComponent();
    }

    private void ViewSpecificReview(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is ReviewDataTemplate template)
            Console.WriteLine(template.Description);
            //ViewModelNavigator.Instance.NavigateTo(new ViewSpecificReviewPageViewModel());
    }
}