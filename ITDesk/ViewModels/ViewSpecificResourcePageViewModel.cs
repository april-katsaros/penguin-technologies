using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Tin Tran
/// This class is used to handle the information on the manage resources page view
/// </summary>
public partial class ViewSpecificResourcePageViewModel : ViewModelBase
{
    private int _currentPageIndex = 0;

    private const int CountPerPage = 10;
    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }
    public int CurrentPage => _currentPageIndex + 1;
    public int TotalPages => (int)Math.Ceiling((double)_resources.Count / CountPerPage);
    private ResourceManager _resourceManager = new ResourceManager(App.Context);

    [ObservableProperty]
    private ObservableCollection<Resource> _resources = new();
    [ObservableProperty]
    private ObservableCollection<Resource> _pagedResources = new();

    public bool IsAdmin => App.SessionManager.ActiveUser is Admin;

    [ObservableProperty]
    private Resource? _selectedResource = null;

    [ObservableProperty]
    private ResourceDataTemplate _selectedResourceData = new();

    [ObservableProperty]
    private bool _isViewingSpecificResource = false;

    public ObservableCollection<string> ResourceTypes { get; } = new() {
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

    [ObservableProperty]
    private double _newAvailableGas = 0;
    [ObservableProperty]
    private double _newGasCons = 0;

    [ObservableProperty]
    private int _newCompressedAirAmt = 0;
    [ObservableProperty]
    private int _newAlcoholAmt = 0;
    [ObservableProperty]
    private int _newMicrofiberAmt = 0;
    [ObservableProperty]
    private int _newPasteAmt = 0;

    [ObservableProperty] private SolidColorBrush _themeTextColour;

    public bool IsViewingListOfResources => !IsViewingSpecificResource && !IsAddingResource;
    public bool IsViewingResourceDetails => IsViewingSpecificResource && !IsAddingResource;
    public bool CleaningResourceTypeSelected => SelectedResourceType == ResourceTypes[1];
    public bool CarResourceTypeSelected => SelectedResourceType == ResourceTypes[2];

    /// <summary>
    /// Constructor for the manage resources page view that initializes:
    /// resources, pagination, and theme
    /// </summary>
    public ViewSpecificResourcePageViewModel(Resource resource)
    {
        Console.WriteLine("ViewSpecificResourcePageViewModel");
        Resources = new ObservableCollection<Resource>(_resourceManager.GetResources());
        NextPageCommand = new RelayCommand(() => Navigate(_currentPageIndex + 1), () => CurrentPage + 1 <= TotalPages);
        PreviousPageCommand = new RelayCommand(() => Navigate(_currentPageIndex - 1), () => CurrentPage - 1 > 0);
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
        Navigate(0);
    }

    /// <summary>
    /// Navigates to the specified page index
    /// *** TAKEN FROM KHYMARI'S VIEWEVENTSPAGEVIEWMODEL.CS ***
    /// </summary>
    /// <param name="pageIndex">The page index</param>
    private void Navigate(int pageIndex)
    {
        _currentPageIndex = pageIndex;
        PagedResources.Clear();

        // Skips to the page index and takes the count per page
        foreach (Resource resource in Resources.Skip(pageIndex * CountPerPage).Take(CountPerPage))
        {
            PagedResources.Add(resource);
        }

        OnPropertyChanged(nameof(CurrentPage));
        OnPropertyChanged(nameof(TotalPages));
        (NextPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
        (PreviousPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    public void StopViewingResource() => IsViewingSpecificResource = false;

    /// <summary>
    /// Sets the selected resource data based on the selected resource.
    /// This method is called when a resource is selected from the data grid.
    /// </summary>
    public void SetSelectedResourceData()
    {
        if (SelectedResource == null) return;
        SelectedResourceData.SetResourceDataTemplate(SelectedResource);
        SetSpecificResourceData();
    }

    /// <summary>
    /// Sets the specific resource data based on the type of resource
    /// </summary>
    private void SetSpecificResourceData()
    {
        if (SelectedResourceData.IsCarResource)
        {
            NewAvailableGas = SelectedResourceData.AvailableGas;
            NewGasCons = SelectedResourceData.GasConsumption;
        }
        else if (SelectedResourceData.IsCleaningResource)
        {
            foreach (ProductInfo p in SelectedResourceData.Products)
            {
                if (p.Product == Product.CompressedAir)
                    NewCompressedAirAmt = p.RemainingAmount;
                else if (p.Product == Product.IsopropylAlcohol)
                    NewAlcoholAmt = p.RemainingAmount;
                else if (p.Product == Product.MicroFiberCloth)
                    NewMicrofiberAmt = p.RemainingAmount;
                else if (p.Product == Product.ThermalPaste)
                    NewPasteAmt = p.RemainingAmount;
            }
        }
    }

    [RelayCommand]
    public void StopAddingResource() => IsAddingResource = false;

    [RelayCommand]
    public void SetIsAddingResource() => IsAddingResource = true;

    /// <summary>
    /// Inserts a resource using the resource manager and updates the resource list
    /// </summary>
    [RelayCommand]
    public void AddResource()
    {
        if (SelectedResourceType == string.Empty) return;

        Resource? newResource = null;
        if (SelectedResourceType == ResourceTypes[0])
        {
            newResource = InsertToolKitResource();
        }
        else if (SelectedResourceType == ResourceTypes[1])
        {
            newResource = InsertCleaningResource();
        }
        else if (SelectedResourceType == ResourceTypes[2])
        {
            newResource = InsertCarResource();
        }
        Resources.Add(newResource);
        IsAddingResource = false;
        Navigate(_currentPageIndex);
    }

    /// <summary>
    /// Updates the details of the selected car resource
    /// </summary>
    [RelayCommand]
    public void EditCarResourceDetails()
    {
        CarResource carResource = (CarResource)SelectedResource;
        carResource.AvailableGas = NewAvailableGas;
        carResource.GasConsumption = NewGasCons;
        _resourceManager.UpdateResource(App.SessionManager.ActiveUser, carResource);
        SetSelectedResourceData();
    }

    /// <summary>
    /// Updates the details of the selected cleaning resource
    /// </summary>
    [RelayCommand]
    public void EditCleaningResourceDetails()
    {
        CleaningResource cleaningResource = (CleaningResource)SelectedResource;
        UpdateCleaningResourceProductDetails(cleaningResource);
        _resourceManager.UpdateResource(App.SessionManager.ActiveUser, cleaningResource);
        SetSelectedResourceData();
    }

    /// <summary>
    /// Updates the product infos of the selected cleaning resource
    /// </summary>
    /// <param name="cleaningResource">The selected cleaning resource</param>
    private void UpdateCleaningResourceProductDetails(CleaningResource cleaningResource)
    {
        foreach (ProductInfo info in cleaningResource.Products)
        {
            if (info.Product == Product.CompressedAir)
            {
                info.RemainingAmount = NewCompressedAirAmt;
            }
            else if (info.Product == Product.IsopropylAlcohol)
            {
                info.RemainingAmount = NewAlcoholAmt;
            }
            else if (info.Product == Product.MicroFiberCloth)
            {
                info.RemainingAmount = NewMicrofiberAmt;
            }
            else if (info.Product == Product.ThermalPaste)
            {
                info.RemainingAmount = NewPasteAmt;
            }
        }
    }

    /// <summary>
    /// Inserts a tool kit resource using the resource manager
    /// </summary>
    /// <returns>The tool kit resource</returns>
    private Resource InsertToolKitResource()
    {
        List<Tool> tools = new() { Tool.Hammer, Tool.PhillipsHeadScrewDriver, Tool.PowerDrill, Tool.ZipTies };
        ToolKitResource toolKitResource = new ToolKitResource("ToolKit", tools);
        _resourceManager.InsertResource(App.SessionManager.ActiveUser, toolKitResource);
        return toolKitResource;
    }

    /// <summary>
    /// Inserts a cleaning resource using the resource manager
    /// </summary>
    /// <returns>The cleaning resource</returns>
    private Resource InsertCleaningResource()
    {
        List<ProductInfo> productInfos = new() {
            new ProductInfo(Product.CompressedAir, CompressedAirAmt),
            new ProductInfo(Product.IsopropylAlcohol, AlcoholAmt),
            new ProductInfo(Product.MicroFiberCloth, MicrofiberAmt),
            new ProductInfo(Product.ThermalPaste, PasteAmt)
        };
        CleaningResource cleaningResource = new CleaningResource("Cleaning", productInfos);
        _resourceManager.InsertResource(App.SessionManager.ActiveUser, cleaningResource);
        return cleaningResource;
    }

    /// <summary>
    /// Inserts a car resource using the resource manager
    /// </summary>
    /// <returns>The car resource</returns>
    private Resource InsertCarResource()
    {
        CarResource carResource = new CarResource("Car", GasAmt, GasCons);
        _resourceManager.InsertResource(App.SessionManager.ActiveUser, carResource);
        return carResource;
    }

    /// <summary>
    /// Called when the isAddingResource bool is changed
    /// </summary>
    /// <param name="value"></param>
    partial void OnIsAddingResourceChanged(bool value)
    {
        OnPropertyChanged(nameof(IsViewingListOfResources));
        OnPropertyChanged(nameof(IsViewingResourceDetails));
        ResetAddingResourceFields();
    }

    /// <summary>
    /// Called when the isViewingResource bool is changed
    /// </summary>
    /// <param name="value"></param>
    partial void OnIsViewingSpecificResourceChanged(bool value)
    {
        OnPropertyChanged(nameof(IsViewingListOfResources));
        OnPropertyChanged(nameof(IsViewingResourceDetails));
        ResetAddingResourceFields();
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
    /// Resets values to default
    /// </summary>
    private void ResetAddingResourceFields()
    {
        SelectedResourceType = string.Empty;
        CompressedAirAmt = 1;
        AlcoholAmt = 1;
        MicrofiberAmt = 1;
        PasteAmt = 1;
        GasAmt = 38;
        GasCons = 0.5;
    }

    /// <summary>
    /// Handles the enter key press functionality
    /// </summary>
    [RelayCommand]
    public void SubmitWithEnterKey()
    {
        if (IsAddingResource)
            AddResource();
        if (IsViewingSpecificResource && SelectedResourceData.IsCleaningResource)
            EditCleaningResourceDetails();
        if (IsViewingSpecificResource && SelectedResourceData.IsCarResource)
            EditCarResourceDetails();
    }

}