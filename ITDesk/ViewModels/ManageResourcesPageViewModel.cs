using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ITDesk.ViewModels;

public partial class ManageResourcesPageViewModel : ViewModelBase
{
    private ResourceManager _resourceManager = new ResourceManager(App.Context);

    public ObservableCollection<Resource> Resources => new ObservableCollection<Resource>(_resourceManager.GetResources());

    public bool IsAdmin => App.SessionManager.ActiveUser is Admin;

    [ObservableProperty]
    private Resource? selectedResource = null;
    
    [ObservableProperty]
    private ResourceDataTemplate selectedResourceData = new();

    [ObservableProperty]
    private bool _isViewingSpecificResource = false;
    

    [RelayCommand]
    public void StopViewingResource() => IsViewingSpecificResource = false;

    /// <summary>
    /// Sets the selected resource data based on the selected resource.
    /// This method is called when a resource is selected from the data grid.
    /// </summary>
    public void SetSelectedResourceData() {
        if (SelectedResource == null) return;
        SelectedResourceData.SetResourceDataTemplate(SelectedResource);
    }

}