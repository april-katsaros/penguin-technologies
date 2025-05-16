using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Avalonia.Media;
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
    
    [ObservableProperty] private SolidColorBrush _themeTextColour;
    
    private bool _isClient = App.SessionManager.ActiveUser.GetType() == typeof(Client);

    public string DisplayUserType => _isClient ? "Employee" : "Client";

    private void LoadEvents()
    {
        List<Event> events = App.EventManager.ViewUserEvents(App.SessionManager.ActiveUser.Id);
        EventsDisplay.Clear();
        foreach (Event item in events)
        {
            string day = item.Date == null ? "None" : item.Date.ToString();
            string employee = item.Employee == null ? "" : item.Employee.Name;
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
                item.Description, 
                ThemeTextColour);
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
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }
    
    public override void Reload()
    {
        LoadEvents();
    }

    public static string GetLocation(Event item)
    {
        if (item.GetType() == typeof(Event))
            return "Dawson College";
        RemoteEvent remoteEvent = (RemoteEvent)item;
        return remoteEvent.Location;
    }
}