using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ITDesk.Models;

namespace ITDesk.Views;

public partial class ViewMarkEventAsActivePageView : UserControl
{
    public ViewMarkEventAsActivePageView()
    {
        InitializeComponent();
    }
    
    private void Back(object sender, RoutedEventArgs e)
    {
        ViewModelNavigator.Instance.GoBack();
    }
}