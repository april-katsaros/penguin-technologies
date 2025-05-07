using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ITDesk.ViewModels;

public partial class ManageResourcesPageViewModel : ViewModelBase
{
    private ResourceManager _resourceManager = new ResourceManager(App.Context);

    public ObservableCollection<Resource> Resources => new ObservableCollection<Resource>(_resourceManager.GetResources());
    
    public bool IsAdmin => App.SessionManager.ActiveUser is Admin;

    public Resource? SelectedResource {get; set;}

    [ObservableProperty]
    private bool _isViewingSpecificResource = false;
    
    [ObservableProperty]
    private string _resourceStr = "";

    [RelayCommand]
    public void StopViewingResource() => IsViewingSpecificResource = false;

}