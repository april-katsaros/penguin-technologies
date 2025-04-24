using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public class ManageResourcesPageViewModel : ViewModelBase
{
    private User? _currentUser = App.SessionManager.ActiveUser;
    
}