using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class NewReviewPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitReviewCommand))]
    private string _selectedEmployee = "None";

    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitReviewCommand))]
    private double rating = 0.5;
    
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitReviewCommand))]
    private string description = string.Empty;

    [ObservableProperty] private SolidColorBrush _themeTextColour;
    public ObservableCollection<string> EmployeeNames { get; set; } = new();

    [ObservableProperty]
    private string _messageBox;

    [ObservableProperty]
    private IBrush _messageColour;

    [ObservableProperty]
    private bool _visibleMessage;

    public NewReviewPageViewModel()
    {
        GetEmployeeNames();
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }
    
    private bool CanSubmit()
    {
        bool validEmployee = SelectedEmployee != "None";
        bool validRating = rating >= 0.5 && rating <= 5.0;
        return validEmployee && validRating;
    }

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private void SubmitReview()
    {
        try
        {
            string empId = App.UserManagement.GetUserByUsername(SelectedEmployee).Id;
            string clientId = App.SessionManager.ActiveUser.Id;
            Review r = new Review(clientId, description, rating, empId);
            App.Context.Reviews.Add(r);
            App.Context.SaveChanges();
            MessageBox = "Review Submitted";
            MessageColour = Brushes.Green;
            ViewModelNavigator.Instance.NavigateTo(new ReviewsPageViewModel());
        }
        catch (Exception ex)
        {
            MessageBox = ex.Message;
            MessageColour = Brushes.Red;
        }
        VisibleMessage = true;
    }

    private void GetEmployeeNames()
    {
        EmployeeNames.Clear();
        EmployeeNames.Add("None");
        List<Employee> employees = App.Context.Employees.ToList();
        foreach (Employee e in employees)
            EmployeeNames.Add(e.Username);
    }
}