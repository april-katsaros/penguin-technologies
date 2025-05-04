using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ITDesk.Views;

public partial class ProfilePageView : UserControl
{
    public ProfilePageView()
    {
        InitializeComponent();
    }

    private void Logout(object sender, RoutedEventArgs e)
    {
        App.SessionManager.LogoutUser();
    }
}