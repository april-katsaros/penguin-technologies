using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ITDesk.ViewModels;

namespace ITDesk.Views;

public partial class ViewMyEventsPageView : UserControl
{
    public ViewMyEventsPageView()
    {
        InitializeComponent();
        DataContext = new ViewMyEventsPageViewModel();
    }
}