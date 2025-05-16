using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

public partial class ViewMyEventsPageView : UserControl
{
    public ViewMyEventsPageView()
    {
        InitializeComponent();
    }

    private void ViewSpecificEvent(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is EventDataTemplate template)
        {
            ViewModelNavigator.Instance.NavigateTo(new ViewSpecificEventPageViewModel(template));
        }
    }

    private void Refresh(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
            ViewModelNavigator.Instance.NavigateTo(new ViewMyEventsPageViewModel());
    }
}