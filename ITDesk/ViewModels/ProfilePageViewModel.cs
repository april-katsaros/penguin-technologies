using System;
using System.ComponentModel.Design;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ITDesk.ViewModels;

public partial class ProfilePageViewModel : ViewModelBase {

    private static User? _activeUser;
    
    [ObservableProperty]
    private string? _username = string.Empty;

    [ObservableProperty]
    private string? _passwordPlaceHolder = string.Empty;

    [ObservableProperty]
    private string? _firstName = string.Empty;

    [ObservableProperty]
    private string? _lastName = string.Empty;
    
    [ObservableProperty]
    private string? _pronouns = string.Empty;

    [ObservableProperty]
    private string? _dateOfBirth = null;
    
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
    private string? message = string.Empty;

    [ObservableProperty]
    private IBrush colour;

    [ObservableProperty]
    private bool isVisibleMessage;

    public ProfilePageViewModel() {
        _activeUser = App.SessionManager.ActiveUser;
        _username = _activeUser.Username;
        _passwordPlaceHolder = "***";
        _firstName = _activeUser.FirstName;
        _lastName = _activeUser.LastName;
        _pronouns = _activeUser.Pronouns;
        _dateOfBirth = _activeUser.DateOfBirth.ToString();
        _description = _activeUser.Description;
        _newDescription = _activeUser.Description;
    }

    private bool CanSubmitPassword() {
        bool validNewPassword = !string.IsNullOrWhiteSpace(NewPassword);
        bool validConfirmedPassword = ConfirmedPassword.Equals(NewPassword);
        return validNewPassword && validConfirmedPassword;
    }

    private bool CanSubmitDescription() {
        bool validDescription = !string.IsNullOrWhiteSpace(NewDescription) && NewDescription != Description;
        return validDescription;
    }

    /// <summary>
    /// If CanSubmitPassword is satisfied calls UpdatePassword
    /// </summary>
    [RelayCommand (CanExecute = nameof(CanSubmitPassword))]
    private void SubmitPassword() {
        (byte[] hash, byte[] salt) hashedPassword = App.Authenticator.HashPassword(NewPassword);
        Password password = new Password(_activeUser.Id, hashedPassword.hash, hashedPassword.salt);
        App.UserManagement.UpdatePassword(_activeUser.Id, password);
        //also show message to user
        Console.WriteLine("Successfully updated password!");
    }

    /// <summary>
    /// If IsDescription is true, updates description, otherwise updates password
    /// </summary>
    [RelayCommand (CanExecute = nameof(CanSubmitDescription))]
    private void SubmitDescription() {
        try {
            App.UserManagement.UpdateProperty(_activeUser, "description", NewDescription);
            Message = "Description updated successfully";
            Colour = Brushes.Green;
        }
        catch (Exception e){
            Message = e.Message;
            Colour = Brushes.Red;
        }
        IsVisibleMessage = true;
    }
} 