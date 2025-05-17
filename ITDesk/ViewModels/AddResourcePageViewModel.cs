using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.ResourceClasses;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Tin Tran
/// This class is used to handle the information on the add resource page view
/// </summary>
public partial class AddResourcePageViewModel : ViewModelBase
{
    public ObservableCollection<string> ResourceTypes { get; } = new() {
        "ToolKit Resource", "Cleaning Resource", "Car Resource"
    };

    [ObservableProperty]
    private string _selectedResourceType = string.Empty;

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

    [ObservableProperty]
    private SolidColorBrush _themeTextColour;

    public bool CleaningResourceTypeSelected => SelectedResourceType == ResourceTypes[1];
    public bool CarResourceTypeSelected => SelectedResourceType == ResourceTypes[2];

    /// <summary>
    /// Constructor for the add resource page viewmodel 
    /// </summary>
    public AddResourcePageViewModel()
    {
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }

    /// <summary>
    /// Creates and inserts a resource using the resource manager and updates the resource list
    /// </summary>
    [RelayCommand]
    public void AddResource()
    {
        if (SelectedResourceType == string.Empty) return;

        Resource? newResource = null;
        if (SelectedResourceType == ResourceTypes[0])
        {
            newResource = CreateToolKitResource();
        }
        else if (SelectedResourceType == ResourceTypes[1])
        {
            newResource = CreateCleaningResource();
        }
        else if (SelectedResourceType == ResourceTypes[2])
        {
            newResource = CreateCarResource();
        }
        App.ResourceManager.InsertResource(App.SessionManager.ActiveUser, newResource);
        ViewModelNavigator.Instance.NavigateTo(new ViewSpecificResourcePageViewModel(newResource));
    }

    /// <summary>
    /// Creates a tool kit resource using the resource manager
    /// </summary>
    /// <returns>The tool kit resource</returns>
    private Resource CreateToolKitResource()
    {
        List<Tool> tools = new() { Tool.Hammer, Tool.PhillipsHeadScrewDriver, Tool.PowerDrill, Tool.ZipTies };
        ToolKitResource toolKitResource = new ToolKitResource("ToolKit", tools);
        return toolKitResource;
    }

    /// <summary>
    /// Creates a cleaning resource using the resource manager
    /// </summary>
    /// <returns>The cleaning resource</returns>
    private Resource CreateCleaningResource()
    {
        List<ProductInfo> productInfos = new() {
            new ProductInfo(Product.CompressedAir, CompressedAirAmt),
            new ProductInfo(Product.IsopropylAlcohol, AlcoholAmt),
            new ProductInfo(Product.MicroFiberCloth, MicrofiberAmt),
            new ProductInfo(Product.ThermalPaste, PasteAmt)
        };
        CleaningResource cleaningResource = new CleaningResource("Cleaning", productInfos);
        return cleaningResource;
    }

    /// <summary>
    /// Creates a car resource using the resource manager
    /// </summary>
    /// <returns>The car resource</returns>
    private Resource CreateCarResource()
    {
        CarResource carResource = new CarResource("Car", GasAmt, GasCons);
        return carResource;
    }

    /// <summary>
    /// Called when the selected resource type is changed
    /// </summary>
    /// <param name="value"></param>
    partial void OnSelectedResourceTypeChanged(string value)
    {
        OnPropertyChanged(nameof(CleaningResourceTypeSelected));
        OnPropertyChanged(nameof(CarResourceTypeSelected));
    }
    
    /// <summary>
    /// Handles the enter key press functionality
    /// </summary>
    [RelayCommand]
    public void SubmitWithEnterKey()
    {
        AddResource();
    }


}