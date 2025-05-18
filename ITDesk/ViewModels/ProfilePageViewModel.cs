using System;
using System.ComponentModel.Design;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ITDesk.ViewModels;

public partial class ProfilePageViewModel : ViewModelBase {

    private static User _activeUser;
    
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
    [NotifyCanExecuteChangedFor(nameof(SubmitWorkTimeCommand))]
    private TimeSpan _newStartTime = new(DateTimeOffset.Now.Hour, DateTimeOffset.Now.Minute, DateTimeOffset.Now.Second);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitWorkTimeCommand))]
    private TimeSpan _newEndTime = new(DateTimeOffset.Now.Hour, DateTimeOffset.Now.Minute, DateTimeOffset.Now.Second);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitWorkTimeCommand))]
    private DateTimeOffset _newYear = DateTimeOffset.Now;

    [ObservableProperty]
    private string? _workTimeMessage = string.Empty;

    [ObservableProperty]
    private IBrush _colour;

    [ObservableProperty]
    private SolidColorBrush _themeTextColour;

    [ObservableProperty]
    private bool _isVisibleDescriptionMessage;

    [ObservableProperty]
    private bool _isVisiblePasswordMessage;

    [ObservableProperty]
    private bool _isVisibleWorkTimeMessage;

    [ObservableProperty]
    public bool _isEmployee = App.SessionManager.ActiveUser.GetType() == typeof(Employee);

    public ProfilePageViewModel() {
        _activeUser = App.SessionManager.ActiveUser;
        _username = _activeUser.Username;
        _oldPassword = App.UserManagement.GetPassword(_activeUser.Id);
        _firstName = _activeUser.FirstName;
        _lastName = _activeUser.LastName;
        _pronouns = _activeUser.Pronouns;
        _dateOfBirth = _activeUser.DateOfBirth.ToString();
        _description = _activeUser.Description;
        _newDescription = _activeUser.Description;
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();

        if (_activeUser is Employee employee) {
            try {
                WorkTime wt = App.Context.WorkTime.Where(w => w.Employees.Contains(employee)).ToList()[0];
                _newStartTime = new(wt.StartTime.Hour, wt.StartTime.Minute, wt.StartTime.Second);
                _newEndTime = new(wt.EndTime.Hour, wt.EndTime.Minute, wt.EndTime.Second);
            }
            catch (ArgumentOutOfRangeException) {
                _newStartTime = new(DateTimeOffset.Now.Hour, DateTimeOffset.Now.Minute, DateTimeOffset.Now.Second);
                _newEndTime = new(DateTimeOffset.Now.Hour, DateTimeOffset.Now.Minute, DateTimeOffset.Now.Second);
            }
        }
    }

    private bool CanSubmitPassword() {
        bool validPassword = !string.IsNullOrWhiteSpace(NewPassword);
        return validPassword;
    }

    private bool CanSubmitDescription() {
        bool validDescription = !string.IsNullOrWhiteSpace(NewDescription) && NewDescription != Description;
        return validDescription;
    }
    
    private bool CanSubmitWorkTime() {
        bool validTimes = NewStartTime < NewEndTime;
        bool validYear = NewYear.Year >= DateTimeOffset.Now.Year;
        return validTimes && validYear;
    }

    /// <summary>
    /// If CanSubmitPassword is satisfied this updates the password
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmitPassword))]
    private void SubmitPassword() {
        if (!App.Authenticator.VerifyPassword(NewPassword, OldPassword)) {
            try {
                (byte[] hash, byte[] salt) hashedPassword = App.Authenticator.HashPassword(NewPassword);
                Password password = new Password(_activeUser.Id, hashedPassword.hash, hashedPassword.salt);
                App.UserManagement.UpdatePassword(_activeUser.Id, password);
                PasswordMessage = "Password updated successfully";
                Colour = Brushes.Green;
            }
            catch (Exception e) {
                PasswordMessage = e.Message;
                Colour = Brushes.Red;
            }

        }
        else {
            PasswordMessage = "New password cannot be the same as your current one";
            Colour = Brushes.Red;
        }
        IsVisiblePasswordMessage = true;
    }

    /// <summary>
    /// If CanSubmitDescription is satisfied this updates the description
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
    
    /// <summary>
    /// If CanSubmitWorkTime is satisfied this updates the worktimes
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmitWorkTime))]
    private void SubmitWorkTime() {
        try {
            Employee e = App.Context.Employees.First(e => e.Id == _activeUser.Id);
            List<WorkTime> oldHours = App.Context.WorkTime.Where(w => w.Employees.Contains(e)).ToList();
            e.WorkingHours.Clear();
            foreach (WorkTime wt in oldHours) {
                App.Context.WorkTime.Remove(wt);
            }
            App.Context.SaveChanges();

            List<WorkTime> newHours = DateTimeListGenerator.GenerateWorkTimes(NewStartTime.Hours, NewStartTime.Minutes, NewEndTime.Hours, NewEndTime.Minutes, NewYear.Year);
            foreach (WorkTime wt in newHours) {
                wt.Employees.Add(e);
                e.WorkingHours.Add(wt);
                App.Context.WorkTime.Add(wt); 
            }
            App.Context.SaveChanges();
            WorkTimeMessage = "Work Time updated successfully";
            Colour = Brushes.Green;
        }
        catch (Exception e) {
            WorkTimeMessage = e.Message;
            Colour = Brushes.Red;
        }
        IsVisibleWorkTimeMessage = true;
    }

    [RelayCommand]
    private void LogoutUser() {
        App.SessionManager.LogoutUser();
        ViewModelNavigator.Instance.NavigateTo(new HomePageViewModel());
    }
} 