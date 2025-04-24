using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public class SettingsPageViewModel : ViewModelBase
{
    private User? _currentUser = App.SessionManager.ActiveUser;
}