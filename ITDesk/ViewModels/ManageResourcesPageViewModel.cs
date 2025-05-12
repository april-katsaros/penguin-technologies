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
    private Resource? _selectedResource = null;
    
    [ObservableProperty]
    private ResourceDataTemplate _selectedResourceData = new();

    [ObservableProperty]
    private bool _isViewingSpecificResource = false;
    
    public ObservableCollection<string> ResourceTypes {get;} = new() {
        "ToolKit Resource", "Cleaning Resource", "Car Resource"
    };

    [ObservableProperty]
    private string _selectedResourceType = string.Empty;

    [ObservableProperty]
    private bool _isAddingResource = false;

    [ObservableProperty]
    private int _compressedAirAmt = 1;
    [ObservableProperty]
    private int _alcoholAmt = 1;
    [ObservableProperty]
    private int _microfiberAmt = 1;
    [ObservableProperty]
    private int _pasteAmt = 1;

    [ObservableProperty]
    private double _gasAmt = 38;
    [ObservableProperty]
    private double _gasCons = 0.5;

    public bool IsViewingListOfResources => !IsViewingSpecificResource && !IsAddingResource;
    public bool IsViewingResourceDetails => IsViewingSpecificResource && !IsAddingResource;
    public bool CleaningResourceTypeSelected => SelectedResourceType == ResourceTypes[1];
    public bool CarResourceTypeSelected => SelectedResourceType == ResourceTypes[2];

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

    [RelayCommand]
    public void SetIsAddingResource() => IsAddingResource = true;

    /// <summary>
    /// Called when the is adding resource changed
    /// </summary>
    /// <param name="value"></param>
    partial void OnIsAddingResourceChanged(bool value) {
        OnPropertyChanged(nameof(IsViewingListOfResources));
        OnPropertyChanged(nameof(IsViewingResourceDetails));
    }

    /// <summary>
    /// Called when the is viewing specific resource changed
    /// </summary>
    /// <param name="value"></param>
    partial void OnIsViewingSpecificResourceChanged(bool value) {
        OnPropertyChanged(nameof(IsViewingListOfResources));
        OnPropertyChanged(nameof(IsViewingResourceDetails));
    }

    partial void OnSelectedResourceTypeChanged(string value) {
        OnPropertyChanged(nameof(CleaningResourceTypeSelected));
        OnPropertyChanged(nameof(CarResourceTypeSelected));
    }

}