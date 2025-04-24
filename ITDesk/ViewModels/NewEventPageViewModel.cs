using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public class NewEventPageViewModel : ViewModelBase
{
    private User? _currentUser = App.SessionManager.ActiveUser;
}