using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.EventClasses;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the view specific event page
/// </summary>
public partial class ViewSpecificEventPageViewModel : ViewModelBase
{
    [ObservableProperty] private EventDataTemplate _currentEventTemplate;

    public IBrush BorderColour => ViewModelNavigator.Instance.GetDarkened("Content");

    /// <summary>
    /// Constructor for the view specific event page view model
    /// Initializes the theme text colour and sets the current event
    /// </summary>
    /// <param name="currentEventTemplate">The current event</param>
    public ViewSpecificEventPageViewModel(EventDataTemplate currentEventTemplate)
    {
        _currentEventTemplate = currentEventTemplate;
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }
    public bool IsClientForCancel => App.SessionManager.ActiveUser.GetType() == typeof(Client) && EventNotCompleted;
    public bool IsEmployeeOrAdmin => App.SessionManager.ActiveUser.GetType() == typeof(Employee) ||
                                     App.SessionManager.ActiveUser.GetType() == typeof(Admin);

    public bool HasEmployee => CurrentEventTemplate.EmployeeName != string.Empty && IsEmployeeOrAdmin;

    public bool EventNotCompleted =>
        App.EventManager.GetSpecificEvent(new Admin(), CurrentEventTemplate.EventId).Status != Status.Completed;

    public bool IsEmployee => App.SessionManager.ActiveUser is Employee;

    [ObservableProperty]
    private string _messageBox;

    [ObservableProperty]
    private IBrush _messageColour;

    [ObservableProperty]
    private bool _visibleMessage = false;

    [ObservableProperty] private SolidColorBrush _themeTextColour;

    /// <summary>
    /// Method to mark an event as completed
    /// </summary>
    [RelayCommand]
    private void CompleteEvent()
    {
        if (!EventNotCompleted)
        {
            MessageColour = Brushes.Green;
            MessageBox = "Event is already completed!";
            VisibleMessage = true;
            return;
        }
        try
        {
            App.EventManager.MarkEventAsCompleted(App.SessionManager.ActiveUser, CurrentEventTemplate.EventId);
            MessageColour = Brushes.Green;
            MessageBox = "Successfully marked the event as completed. Swap views to see changes.";
            CurrentEventTemplate.Status = Status.Completed.ToString();
        }
        catch (Exception e)
        {
            MessageColour = Brushes.Red;
            MessageBox = e.Message;
        }
        VisibleMessage = true;
    }

    /// <summary>
    /// Method to mark an event as cancelled
    /// </summary>
    [RelayCommand]
    private void CancelEvent()
    {
        if (App.EventManager.GetSpecificEvent(new Admin(), CurrentEventTemplate.EventId).Status == Status.Cancelled)
        {
            MessageColour = Brushes.Green;
            MessageBox = "Event is already cancelled!";
            VisibleMessage = true;
            return;
        }
        try
        {
            App.EventManager.MarkEventAsCancelled(App.SessionManager.ActiveUser, CurrentEventTemplate.EventId);
            MessageColour = Brushes.Green;
            MessageBox = "Successfully cancelled the event.";
            CurrentEventTemplate.Status = Status.Cancelled.ToString();
        }
        catch (Exception e)
        {
            MessageColour = Brushes.Red;
            MessageBox = e.Message;
        }
        VisibleMessage = true;
    }

    /// <summary>
    /// Method to remove an employee from an event
    /// </summary>
    [RelayCommand]
    private void RemoveEmployee()
    {
        if (App.EventManager.GetSpecificEvent(new Admin(), CurrentEventTemplate.EventId).Employee == null)
        {
            MessageColour = Brushes.Green;
            MessageBox = "Employee already removed!";
            VisibleMessage = true;
            return;
        }
        try
        {
            App.EventManager.RemoveCurrentEmployeeFromEvent(App.SessionManager.ActiveUser, CurrentEventTemplate.EventId);
            MessageColour = Brushes.Green;
            CurrentEventTemplate.EmployeeName = string.Empty;
            MessageBox = "Successfully removed the employee from the event.";
        }
        catch (Exception e)
        {
            MessageColour = Brushes.Red;
            MessageBox = e.Message;
        }
        VisibleMessage = true;
    }

    /// <summary>
    /// Method that allows for an employee to join an event
    /// </summary>
    [RelayCommand]
    private void JoinEvent()
    {
        try
        {
            App.EventManager.ChangeEventAsignee(App.SessionManager.ActiveUser, CurrentEventTemplate.EventId);
            MessageColour = Brushes.Green;
            CurrentEventTemplate.EmployeeName = App.SessionManager.ActiveUser.Name;
            MessageBox = "Successfully joined the event.";
        }
        catch (Exception e)
        {
            MessageColour = Brushes.Red;
            MessageBox = e.Message;
        }
        VisibleMessage = true;
    }
}