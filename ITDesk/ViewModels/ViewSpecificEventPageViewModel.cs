using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.EventClasses;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class ViewSpecificEventPageViewModel : ViewModelBase
{
    [ObservableProperty] private EventDataTemplate _currentEventTemplate;
    
    public IBrush BorderColour => ViewModelNavigator.Instance.GetDarkened("Content");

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