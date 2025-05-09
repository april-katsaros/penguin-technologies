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
        //DataContext = new ViewMyEventsPageViewModel();
    }

    private void ViewSpecificEvent(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is EventDataTemplate template)
        {
            Console.WriteLine($"Clicked: {template.EventId}");
            ViewModelNavigator.Instance.NavigateTo(new ViewSpecificEventPageViewModel(template));
        }
    }
}