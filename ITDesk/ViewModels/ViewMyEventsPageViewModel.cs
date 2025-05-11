using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.EventClasses;
using ITDesk.Models;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore;

namespace ITDesk.ViewModels;

public partial class ViewMyEventsPageViewModel : ViewModelBase
{
    public ObservableCollection<EventDataTemplate> EventsDisplay { get; } = new();
    public ObservableCollection<string> Events { get; } = new();
    
    private bool _isClient = App.SessionManager.ActiveUser.GetType() == typeof(Client);
    
    [ObservableProperty]
    private string _currentEvent = "All";
    
    [ObservableProperty]
    private EventDataTemplate? _currentEventTemplate;
    
    public bool IsSpecificEvent => !CurrentEvent.Equals("All");

    public string DisplayUserType => _isClient ? "Employee" : "Client";

    private void EventIds()
    {
        Events.Clear();
        Events.Add("All");
        List<Event> events = App.EventManager.ViewUserEvents(App.SessionManager.ActiveUser.Id);
        foreach (Event item in events)
        {
            Events.Add(item.Id);
        }
    }

    private void LoadEvents()
    {
        List<Event> events = App.EventManager.ViewUserEvents(App.SessionManager.ActiveUser.Id);
        EventsDisplay.Clear();
        foreach (Event item in events)
        {
            string day = item.Date == null ? "None" : item.Date.ToString();
            string employee = item.Employee == null ? "None" : item.Employee.Name;
            string location = GetLocation(item);
            string status = Regex.Replace(item.Status.ToString(), "(?<!^)([A-Z])", " $1");
            string cost = item.EmployeeId == null ? "Calculating..." : item.TotalCost() + "$";
            EventDataTemplate e = new EventDataTemplate(item.Id,
                item.Client.Name,
                day,
                item.Task.Name,
                employee,
                status,
                location,
                cost,
                item.Description);
            if (item.GetType() == typeof(RemoteEvent))
            {
                RemoteEvent r = (RemoteEvent)item;
                e.IsRemote = true;
                e.RemoteDistance = r.RouteResult.Distance + "m";
                e.RemoteDuration = r.RouteResult.Duration;
            }
            EventsDisplay.Add(e);
            
        }
    }

    public ViewMyEventsPageViewModel()
    {
        LoadEvents();
        EventIds();
    }

    [RelayCommand]
    private void Reload()
    {
        LoadEvents();
        EventIds();
    }

    public static string GetLocation(Event item)
    {
        if (item.GetType() == typeof(Event))
            return "Dawson College";
        RemoteEvent remoteEvent = (RemoteEvent)item;
        return remoteEvent.Location;
    }

    partial void OnCurrentEventChanged(string value)
    {
        OnPropertyChanged(nameof(IsSpecificEvent));
        if (value.Equals("All"))
        {
            CurrentEventTemplate = null;
            return;
        }
        CurrentEventTemplate = EventsDisplay.First(e => e.EventId == value);
    }
}