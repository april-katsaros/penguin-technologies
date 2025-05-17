using Avalonia.Controls;
using Avalonia.Interactivity;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Tin Tran
/// Class that handles the code behind the login page view
/// </summary>
public partial class LoginPageView : UserControl
{
    /// <summary>
    /// Constructor that initializes the login page view
    /// </summary>
    public LoginPageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Navigates to the register page
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void RegisterUser(object sender, RoutedEventArgs e)
    {
        if (sender is Button)
            ViewModelNavigator.Instance.NavigateTo(new RegisterPageViewModel());
    }

}