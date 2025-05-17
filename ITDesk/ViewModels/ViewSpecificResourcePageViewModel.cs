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
/// This class is used to handle the information on the view specific resource page
/// </summary>
public partial class ViewSpecificResourcePageViewModel : ViewModelBase
{

    [ObservableProperty]
    private Resource? _selectedResource = null;

    [ObservableProperty]
    private string? _title = string.Empty;

    [ObservableProperty]
    private ResourceDataTemplate _selectedResourceData = new();

    [ObservableProperty]
    private string _selectedResourceType = string.Empty;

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

    [ObservableProperty]
    private SolidColorBrush _themeTextColour;

    /// <summary>
    /// Constructor for the view specific resource page view
    /// </summary>
    public ViewSpecificResourcePageViewModel(Resource resource)
    {
        SelectedResource = resource;
        SetSelectedResourceDataForView();
        Title = $"Viewing {resource.Name} Resource Details";

        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }

    /// <summary>
    /// Sets the selected resource data based on the selected resource for the view
    /// </summary>
    public void SetSelectedResourceDataForView()
    {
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

    /// <summary>
    /// Updates the details of the selected car resource
    /// </summary>
    [RelayCommand]
    public void EditCarResourceDetails()
    {
        CarResource carResource = (CarResource)SelectedResource;
        carResource.AvailableGas = NewAvailableGas;
        carResource.GasConsumption = NewGasCons;
        App.ResourceManager.UpdateResource(App.SessionManager.ActiveUser, carResource);
        SetSelectedResourceDataForView();
    }

    /// <summary>
    /// Updates the details of the selected cleaning resource
    /// </summary>
    [RelayCommand]
    public void EditCleaningResourceDetails()
    {
        CleaningResource cleaningResource = (CleaningResource)SelectedResource;
        UpdateCleaningResourceProductDetails(cleaningResource);
        App.ResourceManager.UpdateResource(App.SessionManager.ActiveUser, cleaningResource);
        SetSelectedResourceDataForView();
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
    /// Handles the enter key press functionality
    /// </summary>
    [RelayCommand]
    public void SubmitWithEnterKey()
    {
        if (SelectedResourceData.IsCleaningResource)
            EditCleaningResourceDetails();
        if (SelectedResourceData.IsCarResource)
            EditCarResourceDetails();
    }

}