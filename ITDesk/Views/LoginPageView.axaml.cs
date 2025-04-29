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
        // https://docs.avaloniaui.net/docs/concepts/input/hotkeys
        HotKeyManager.SetHotKey(LoginButton, new Avalonia.Input.KeyGesture(Avalonia.Input.Key.Enter));
    }

    private void LoginUser(object? sender, RoutedEventArgs e) {
        string username = Username.Text;
        string password = Password.Text;
        bool nullInput = string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password);
        if(nullInput) {
            Console.WriteLine("Please enter a username and password.");
            return;
        }
        User? user = App.UserManagement.GetUserByUsername(username.Trim());
        // TODO: FLASH MESSAGE IF NOT WORK
        if(user == null) {
            Console.WriteLine("User not found.");
            return;
        }
        Password passwordCheck = App.UserManagement.GetPassword(user.Id);
        bool successfulLogin = _authenticator.VerifyPassword(password, passwordCheck);
        if (!successfulLogin) {
            Console.WriteLine("Invalid username or password.");
            return;
        }
        App.SessionManager.ActiveUser = user;
        Console.WriteLine("Login successful.");
    }

}