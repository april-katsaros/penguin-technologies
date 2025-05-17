using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Tin Tran
/// Class that handles the code behind the authentication page view
/// </summary>
public partial class RegisterPageView : UserControl
{
    /// <summary>
    /// Constructor that initializes the authentication page view
    /// </summary>
    public RegisterPageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Navigates to the login page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void LoginUser(object sender, RoutedEventArgs e) {
        if (sender is Button)
            ViewModelNavigator.Instance.NavigateTo(new LoginPageViewModel());
    }

}