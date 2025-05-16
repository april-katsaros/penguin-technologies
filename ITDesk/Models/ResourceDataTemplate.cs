using ITDesk.ResourceClasses;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ITDesk.Models;

/// <summary>
/// Author: Tin Tran
/// This class is used to store information about a resource
/// </summary>
public partial class ResourceDataTemplate : ObservableObject
{

    [ObservableProperty]
    private string resourceName = string.Empty;

    [ObservableProperty]
    private string resourceId = string.Empty;

    [ObservableProperty]
    private bool isToolKitResource = false;
    [ObservableProperty]
    private ObservableCollection<Tool> tools = new();

    [ObservableProperty]
    private bool isCleaningResource = false;
    [ObservableProperty]
    private ObservableCollection<ProductInfo> products = new();

    [ObservableProperty]
    private bool isCarResource = false;
    [ObservableProperty]
    private double availableGas = 0;
    [ObservableProperty]
    private double gasConsumption = 0;

    /// <summary>
    /// Sets the resource data template based on the type of resource.
    /// </summary>
    /// <param name="r">The resource</param>
    public void SetResourceDataTemplate(Resource r)
    {
        ResourceName = r.Name;
        ResourceId = r.Id;

        IsToolKitResource = r is ToolKitResource;
        IsCleaningResource = r is CleaningResource;
        IsCarResource = r is CarResource;

        SetSpecificResourceData(r);
    }

    /// <summary>
    /// Sets the specific resource data based on the type of resource.
    /// </summary>
    /// <param name="r">The resource</param>
    private void SetSpecificResourceData(Resource r)
    {
        if (IsToolKitResource)
        {
            ToolKitResource toolKit = (ToolKitResource)r;
            Tools = new ObservableCollection<Tool>(toolKit.Tools);
        }
        else if (IsCleaningResource)
        {
            CleaningResource cleaning = (CleaningResource)r;
            Products = new ObservableCollection<ProductInfo>(cleaning.Products);
        }
        else if (IsCarResource)
        {
            CarResource car = (CarResource)r;
            AvailableGas = car.AvailableGas;
            GasConsumption = car.GasConsumption;
        }
    }

}