using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class LoginPageViewModel : ViewModelBase
{
    private Authenticator _authenticator = new Authenticator();
    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginUserCommand))]
    private string? _username = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginUserCommand))]
    private string? _password = string.Empty;

    private bool CanLoginUser() => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

    [RelayCommand (CanExecute = nameof(CanLoginUser))]
    private void LoginUser() {
        User? user = App.UserManagement.GetUserByUsername(Username.Trim());
        // TODO: FLASH MESSAGE IF NOT WORK
        if(user == null) {
            Console.WriteLine("User not found.");
            return;
        }
        Password passwordCheck = App.UserManagement.GetPassword(user.Id);
        bool successfulLogin = _authenticator.VerifyPassword(Password, passwordCheck);
        if (!successfulLogin) {
            Console.WriteLine("Invalid username or password.");
            return;
        }
        App.SessionManager.ActiveUser = user;
        Console.WriteLine("Login successful.");
    }

}