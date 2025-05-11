using ITDesk.ResourceClasses;

using CommunityToolkit.Mvvm.ComponentModel;

namespace ITDesk.Models;

public partial class ResourceType : ObservableObject{
    
    [ObservableProperty]
    private bool isToolKitResource = false;
    [ObservableProperty]
    private bool isCleaningResource = false;
    [ObservableProperty]
    private bool isCarResource = false;

    public ResourceType() {}

    public void SetResourceType(Resource r) {
        IsToolKitResource = r is ToolKitResource;
        IsCleaningResource = r is CleaningResource;
        IsCarResource = r is CarResource;
    } 

}