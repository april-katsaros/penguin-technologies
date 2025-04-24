using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class LoginPageViewModel : ViewModelBase
{
    private User? _currentUser = App.SessionManager.ActiveUser;
}