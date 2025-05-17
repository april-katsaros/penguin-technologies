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
public partial class ManageResourcesPageViewModel : ViewModelBase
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

    [ObservableProperty] private SolidColorBrush _themeTextColour;

    /// <summary>
    /// Constructor for the manage resources page view that initializes:
    /// resources, pagination, and theme
    /// </summary>
    public ManageResourcesPageViewModel()
    {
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

}