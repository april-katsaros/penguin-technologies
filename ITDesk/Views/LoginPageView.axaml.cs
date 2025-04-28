using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;

namespace ITDesk.Views;

public partial class LoginPageView : UserControl
{
    private Authenticator _authenticator = new Authenticator();
    public LoginPageView()
    {
        InitializeComponent();
    }

    private void LoginUser(object? sender, RoutedEventArgs e) {
        bool nullCheck = Username.Text is null || Password.Text is null;
        if( nullCheck || Username.Text.Trim() == "" || Password.Text.Trim() == "") {
            Console.WriteLine("Please enter a username and password.");
            return;
        }
        User? user = App.UserManagement.GetUserByUsername(Username.Text.Trim());
        // TODO: FLASH MESSAGE IF NOT WORK
        if(user == null) {
            Console.WriteLine("User not found.");
            return;
        }
        Password passwordCheck = App.UserManagement.GetPassword(user.Id);
        bool successfulLogin = _authenticator.VerifyPassword(Password.Text, passwordCheck);
        if (!successfulLogin) {
            Console.WriteLine("Invalid username or password.");
            return;
        }
        App.SessionManager.ActiveUser = user;
        Console.WriteLine("Login successful.");
    }

}