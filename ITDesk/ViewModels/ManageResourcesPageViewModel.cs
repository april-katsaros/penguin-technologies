using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class ManageResourcesPageViewModel : ViewModelBase
{
    private ResourceManager _resourceManager = new ResourceManager(App.Context);

    public ObservableCollection<Resource> Resources => new ObservableCollection<Resource>(_resourceManager.GetResources());

    public bool IsAdmin => App.SessionManager.ActiveUser is Admin;

    

}