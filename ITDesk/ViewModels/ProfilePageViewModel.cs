using System;
using System.ComponentModel.Design;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class ProfilePageViewModel : ViewModelBase {

    private static User? _activeUser;
    
    [ObservableProperty]
    private string? _username = string.Empty;

    [ObservableProperty]
    private string? _fullName = string.Empty;

    [ObservableProperty]
    private string? dateOfBirth = string.Empty;

    [ObservableProperty]
    private string? _pronouns = string.Empty;

    [ObservableProperty]
    private DateTimeOffset? _dateOfBirth = null;
    
    [ObservableProperty]
    private string? _description = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitPasswordCommand))]
    private string? _newPassword = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitPasswordCommand))]
    private string? _confirmedPassword = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitDescriptionCommand))]
    private string? _newDescription = string.Empty;

    [ObservableProperty]
    private string _passwordOrDescriptionUpdate = "Password";

    public bool IsDescription => PasswordOrDescriptionUpdate == "Description";

    public ProfilePageViewModel() {
        _activeUser = App.SessionManager.ActiveUser;
        _username = _activeUser.Username;
        _fullName = _activeUser.FirstName + ' ' + _activeUser.LastName;
        _pronouns = _activeUser.Pronouns;
        _dateOfBirth = _activeUser.DateOfBirth;
        _description = _activeUser.Description;
    }

    private bool CanSubmitPassword() {
        bool validNewPassword = !string.IsNullOrWhiteSpace(NewPassword);
        bool validConfirmedPassword = ConfirmedPassword.Equals(NewPassword);
        return validNewPassword && validConfirmedPassword;
    }

    private bool CanSubmitDescription() {
        bool validDescription = !string.IsNullOrWhiteSpace(NewDescription);
        return validDescription;
    }

    /// <summary>
    /// If CanSubmitPassword is satisfied calls UpdatePassword
    /// </summary>
    [RelayCommand (CanExecute = nameof(CanSubmitPassword))]
    private void SubmitPassword() {
        UpdatePassword();
    }

    /// <summary>
    /// If IsDescription is true, updates description, otherwise updates password
    /// </summary>
    [RelayCommand (CanExecute = nameof(CanSubmitPassword))]
    private void SubmitDescription() {
        UpdateDescription();
    }

    /// <summary>
    /// Updates active user's password
    /// </summary>
    [RelayCommand]
    private void UpdatePassword() {
        (byte[] hash, byte[] salt) hashedPassword = App.Authenticator.HashPassword(NewPassword);
        Password password = new Password(_activeUser.Id, hashedPassword.hash, hashedPassword.salt);
        App.UserManagement.UpdatePassword(_activeUser.Id, password);
        //also show message to user
        Console.WriteLine("Successfully updated password!");
    }

    /// <summary>
    /// Updates active user's description
    /// </summary>
    [RelayCommand]
    private void UpdateDescription() {
        App.UserManagement.UpdateProperty(_activeUser, "description", NewDescription);
        ///also show message to user
        Console.WriteLine("Successfully updated description!");
    }
} 