using System;
using CommunityToolkit.Mvvm.ComponentModel;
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
} 