using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;
using ITDesk.EventClasses;
using ITDesk.Models;
using Task = ITDesk.EventClasses.Task;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Tin Tran
/// Viewmodel that controls the login view used for logging in
/// </summary>
public partial class LoginPageViewModel : ViewModelBase
{

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginUserCommand))]
    private string? _username = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginUserCommand))]
    private string? _password = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginUserCommand))]
    private string? _errorMessage = string.Empty;

    [ObservableProperty]
    private SolidColorBrush _themeTextColour;

    /// <summary>
    /// Default constructor that sets the theme text colour
    /// </summary>
    public LoginPageViewModel() {
        ThemeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }

    /// <summary>
    /// Checks if the inputs for the login are valid
    /// </summary>
    /// <returns>True if the inputs are valid</returns>
    private bool _canSubmit() {
        bool validUsername = !string.IsNullOrWhiteSpace(Username);
        bool validPassword = !string.IsNullOrWhiteSpace(Password);
        return validUsername && validPassword;
    }

    public bool ErrorMessageExists => !string.IsNullOrWhiteSpace(ErrorMessage);

    /// <summary>
    /// Login the user.
    /// </summary>
    [RelayCommand(CanExecute = nameof(_canSubmit))]
    public void LoginUser() {
        User? user = App.UserManagement.GetUserByUsername(Username.Trim());
        if(user == null) {
            ErrorMessage = "User not found.";
            return;
        }
        Password passwordCheck = App.UserManagement.GetPassword(user.Id);
        bool successfulLogin = App.Authenticator.VerifyPassword(Password, passwordCheck);
        if (!successfulLogin)
        {
            ErrorMessage = "Invalid username or password.";
            return;
        }
        App.SessionManager.ActiveUser = user;
    }

    /// <summary>
    /// Called when the error message changed.
    /// </summary>
    /// <param name="value">The new value</param>
    partial void OnErrorMessageChanged(string value) {
        OnPropertyChanged(nameof(ErrorMessageExists));
    }

}