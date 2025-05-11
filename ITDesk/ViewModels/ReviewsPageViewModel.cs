using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class ReviewsPageViewModel : ViewModelBase
{
    private int _currentPageIndex = 0;
    private const int CountPerPage = 10;
    public ObservableCollection<ReviewDataTemplate> AllReviews { get; } = new();
    public ObservableCollection<ReviewDataTemplate> FilteredReviews { get; set; } = new();
    public ObservableCollection<ReviewDataTemplate> PagedReviews { get; set; } = new();
    public int CurrentPage => _currentPageIndex + 1;
    public int TotalPages => (int)Math.Ceiling((double)AllReviews.Count / CountPerPage);
    [ObservableProperty]
    private string _selectedEmployeeFilter = "All";
    
    public ObservableCollection<string> EmployeeFilterOptions { get; set; } = new();
    
    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }

    public ReviewsPageViewModel()
    {
        LoadAllReviews();
        GetAllEmployees();
        FilteredReviews = new ObservableCollection<ReviewDataTemplate>(AllReviews);
        NextPageCommand = new RelayCommand(() => Navigate(_currentPageIndex + 1), () => CurrentPage + 1 <= TotalPages);
        PreviousPageCommand = new RelayCommand(() => Navigate(_currentPageIndex - 1), () => CurrentPage - 1 > 0);

        Navigate(0);
    }

    [RelayCommand]
    private void SubmitFilter()
    {
        List<Review> filtered = App.Context.Reviews.ToList();
        if (SelectedEmployeeFilter != "All")
        {
            string id = App.UserManagement.GetUserByUsername(SelectedEmployeeFilter).Id;
            filtered = filtered.Where(r => r.EmployeeId == id).ToList();
        }

        List<ReviewDataTemplate> templates = GenerateList(filtered);
        FilteredReviews.Clear();
        foreach (var f in templates)
        {
            FilteredReviews.Add(f);
        }
        Navigate(0);
    }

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

    private void LoadAllReviews()
    {
        List<Review> reviews = App.Context.Reviews.ToList();
        List<ReviewDataTemplate> templates = GenerateList(reviews);
        foreach (var re in templates)
            AllReviews.Add(re);
    }

    private List<ReviewDataTemplate> GenerateList(List<Review> reviews)
    {
        List<ReviewDataTemplate> templates = new();
        foreach (Review r in reviews)
        {
            string client = App.UserManagement.GetUserById(r.ClientId).Username;
            string employee = App.UserManagement.GetUserById(r.EmployeeId).Username;
            string desc = r.Text is null ? "" : r.Text;
            double rating = r.StarRating;
            templates.Add(new ReviewDataTemplate(client, employee, rating, desc));
        }
        return templates;
    }

    private void GetAllEmployees()
    {
        List<Employee> employees = App.Context.Employees.ToList();
        EmployeeFilterOptions.Clear();
        EmployeeFilterOptions.Add("All");
        if (employees.Any())
            foreach (Employee e in employees)
                EmployeeFilterOptions.Add(e.Username);
    }

    public override void Reload()
    {
        LoadAllReviews();
        GetAllEmployees();
        SelectedEmployeeFilter = "All";
    }
}