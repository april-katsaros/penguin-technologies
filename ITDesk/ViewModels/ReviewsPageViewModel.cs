using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the reviews page view
/// </summary>
public partial class ReviewsPageViewModel : ViewModelBase
{
    private int _currentPageIndex = 0;
    private const int CountPerPage = 10;

    [ObservableProperty]
    private IBrush _borderColour;
    public ObservableCollection<ReviewDataTemplate> AllReviews { get; } = new();
    public ObservableCollection<ReviewDataTemplate> FilteredReviews { get; set; } = new();
    public ObservableCollection<ReviewDataTemplate> PagedReviews { get; set; } = new();
    public int CurrentPage => _currentPageIndex + 1;
    public int TotalPages => (int)Math.Ceiling((double)AllReviews.Count / CountPerPage);
    [ObservableProperty]
    private string _selectedEmployeeFilter = "All";

    [ObservableProperty]
    private bool _hasFilter;
    [ObservableProperty]
    private string _employeeRating;

    [ObservableProperty] private SolidColorBrush _themeTextColour;

    public ObservableCollection<string> EmployeeFilterOptions { get; set; } = new();

    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }

    /// <summary>
    /// Constructor for the reviews page view that initializes: 
    /// all reviews, employees, pagination, and theme
    /// </summary>
    public ReviewsPageViewModel()
    {
        BorderColour = ViewModelNavigator.Instance.GetDarkened("Content");
        LoadAllReviews();
        GetAllEmployees();
        FilteredReviews = new ObservableCollection<ReviewDataTemplate>(AllReviews);
        NextPageCommand = new RelayCommand(() => Navigate(_currentPageIndex + 1), () => CurrentPage + 1 <= TotalPages);
        PreviousPageCommand = new RelayCommand(() => Navigate(_currentPageIndex - 1), () => CurrentPage - 1 > 0);
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
        Navigate(0);
    }

    /// <summary>
    /// Method to submit the filter and update the filtered reviews
    /// </summary>
    [RelayCommand]
    private void SubmitFilter()
    {
        HasFilter = false;
        List<Review> filtered = App.Context.Reviews.ToList();
        if (SelectedEmployeeFilter != "All")
        {
            Employee u = App.UserManagement.GetUserByUsername(SelectedEmployeeFilter) as Employee;
            filtered = filtered.Where(r => r.EmployeeId == u.Id).ToList();
            u.Reviews = filtered;
            EmployeeRating = u.StarRating.ToString() is "NaN" ? $"{u.Username} has no reviews" : $"{u.Username}'s rating is: {u.StarRating} stars";
            HasFilter = true;
        }

        List<ReviewDataTemplate> templates = GenerateList(filtered);
        FilteredReviews.Clear();
        foreach (var f in templates)
        {
            FilteredReviews.Add(f);
        }
        Navigate(0);
    }

    /// <summary>
    /// Navigates to the specified review page index
    /// </summary>
    /// <param name="pageIndex">The index of the page</param>
    private void Navigate(int pageIndex)
    {
        _currentPageIndex = pageIndex;
        PagedReviews.Clear();

        foreach (ReviewDataTemplate template in FilteredReviews.Skip(pageIndex * CountPerPage).Take(CountPerPage))
            PagedReviews.Add(template);

        OnPropertyChanged(nameof(CurrentPage));
        OnPropertyChanged(nameof(TotalPages));
        (NextPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
        (PreviousPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Method to load all the reviews and create a list of review data templates
    /// </summary>
    private void LoadAllReviews()
    {
        List<Review> reviews = App.Context.Reviews.ToList();
        List<ReviewDataTemplate> templates = GenerateList(reviews);
        foreach (var re in templates)
            AllReviews.Add(re);
    }

    /// <summary>
    /// Method to generate a list of review data templates
    /// </summary>
    /// <param name="reviews">The list of reviews</param>
    /// <returns>A list of review data templates</returns>
    private List<ReviewDataTemplate> GenerateList(List<Review> reviews)
    {
        List<ReviewDataTemplate> templates = new();
        foreach (Review r in reviews)
        {
            string client = App.UserManagement.GetUserById(r.ClientId).Username;
            string employee = App.UserManagement.GetUserById(r.EmployeeId).Username;
            string desc = r.Text is null ? "" : r.Text;
            double rating = r.StarRating;
            templates.Add(new ReviewDataTemplate(client, employee, rating, desc, ThemeTextColour));
        }
        return templates;
    }

    /// <summary>
    /// Method to get all the employees
    /// </summary>
    private void GetAllEmployees()
    {
        List<Employee> employees = App.Context.Employees.ToList();
        EmployeeFilterOptions.Clear();
        EmployeeFilterOptions.Add("All");
        if (employees.Any())
            foreach (Employee e in employees)
                EmployeeFilterOptions.Add(e.Username);
    }

    /// <summary>
    /// Method to reload the page
    /// </summary>
    public override void Reload()
    {
        LoadAllReviews();
        GetAllEmployees();
        SelectedEmployeeFilter = "All";
    }
}