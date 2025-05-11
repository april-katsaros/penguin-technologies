using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ITDesk.ViewModels;

namespace ITDesk.Views;

public partial class ViewEventsPageView : UserControl
{
    public ViewEventsPageView()
    {
        InitializeComponent();
        DataContext = new ViewEventsPageViewModel();
    }
}