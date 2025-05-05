using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class ProfilePageViewModel : ViewModelBase {
    private static SessionManager _sessionManager = new SessionManager();

    private User? _activeUser = _sessionManager.ActiveUser;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitFieldsCommand))]
    private string? _newPassword = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitFieldsCommand))]
    private string? _confirmedPassword = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitFieldsCommand))]
    private string? _newDescription = string.Empty;

    [ObservableProperty]
    private string _passwordOrDescriptionUpdate = "Password";

    public bool IsDescription => PasswordOrDescriptionUpdate == "Description";


    private bool CanSubmitPassword() {
        bool validNewPassword = !string.IsNullOrWhiteSpace(NewPassword);
        bool validConfirmedPassword = ConfirmedPassword.Equals(NewPassword);
        return validNewPassword && validConfirmedPassword;
    }

    private bool CanSubmitDescription() {
        bool validDescription = !string.IsNullOrWhiteSpace(NewDescription);
        return validDescription;
    }

    
} 