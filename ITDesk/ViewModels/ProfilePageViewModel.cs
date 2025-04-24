using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public class ProfilePageViewModel : ViewModelBase
{
    private User? _currentUser = App.SessionManager.ActiveUser;
}