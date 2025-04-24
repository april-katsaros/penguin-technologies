using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public class ViewEventsPageViewModel : ViewModelBase
{
    private User? _currentUser = App.SessionManager.ActiveUser;
}