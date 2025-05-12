using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ITDesk.Models;

namespace ITDesk.Views;

public partial class ViewSpecificReviewPageView : UserControl
{
    public ViewSpecificReviewPageView()
    {
        InitializeComponent();
    }
    
    private void Back(object sender, RoutedEventArgs e)
    {
        ViewModelNavigator.Instance.GoBack();
    }
}