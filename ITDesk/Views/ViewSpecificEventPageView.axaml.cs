using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

public partial class ViewSpecificEventPageView : UserControl
{
    public ViewSpecificEventPageView()
    {
        InitializeComponent();
    }

    private void Back(object sender, RoutedEventArgs e)
    {
        ViewModelNavigator.Instance.GoBack();
    }
}