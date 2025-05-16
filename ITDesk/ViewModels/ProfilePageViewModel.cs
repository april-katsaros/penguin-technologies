using System;
using System.ComponentModel.Design;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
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
    private Password? _oldPassword = null;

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
    private string? _descriptionMessage = string.Empty;

    [ObservableProperty]
    private string? _passwordMessage = string.Empty;

    [ObservableProperty]
    private IBrush _colour;

    [ObservableProperty]
    private SolidColorBrush _themeTextColour;

    [ObservableProperty]
    private bool _isVisibleDescriptionMessage;

    [ObservableProperty]
    private bool _isVisiblePasswordMessage;

    public ProfilePageViewModel() {
        _activeUser = App.SessionManager.ActiveUser;
        _username = _activeUser.Username;
        _oldPassword = App.UserManagement.GetPassword(_activeUser.Id);
        _passwordPlaceHolder = "***";
        _firstName = _activeUser.FirstName;
        _lastName = _activeUser.LastName;
        _pronouns = _activeUser.Pronouns;
        _dateOfBirth = _activeUser.DateOfBirth.ToString();
        _description = _activeUser.Description;
        _newDescription = _activeUser.Description;
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }

    private bool CanSubmitPassword() {
        bool validPassword = !string.IsNullOrWhiteSpace(NewPassword);
        return validPassword;
    }

    private bool CanSubmitDescription() {
        bool validDescription = !string.IsNullOrWhiteSpace(NewDescription) && NewDescription != Description;
        return validDescription;
    }

    /// <summary>
    /// If CanSubmitPassword is satisfied calls UpdatePassword
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmitPassword))]
    private void SubmitPassword()
    {
        if (!App.Authenticator.VerifyPassword(NewPassword, OldPassword))
        {
            try
            {
                (byte[] hash, byte[] salt) hashedPassword = App.Authenticator.HashPassword(NewPassword);
                Password password = new Password(_activeUser.Id, hashedPassword.hash, hashedPassword.salt);
                App.UserManagement.UpdatePassword(_activeUser.Id, password);
                PasswordMessage = "Password updated successfully";
                Colour = Brushes.Green;
            }
            catch (Exception e)
            {
                PasswordMessage = e.Message;
                Colour = Brushes.Red;
            }

        }
        else
        {
            PasswordMessage = "New password cannot be the same as your current one";
            Colour = Brushes.Red;
        }
        IsVisiblePasswordMessage = true;
    }

    /// <summary>
    /// If IsDescription is true, updates description, otherwise updates password
    /// </summary>
    [RelayCommand (CanExecute = nameof(CanSubmitDescription))]
    private void SubmitDescription() {
        try {
            App.UserManagement.UpdateProperty(_activeUser, "description", NewDescription);
            DescriptionMessage = "Description updated successfully";
            Colour = Brushes.Green;
        }
        catch (Exception e){
            DescriptionMessage = e.Message;
            Colour = Brushes.Red;
        }
        IsVisibleDescriptionMessage = true;
    }

    [RelayCommand]
    private void LogoutUser() {
        App.SessionManager.LogoutUser();
        ViewModelNavigator.Instance.NavigateTo(new HomePageViewModel());
    }
} 