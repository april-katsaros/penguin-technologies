using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.EventClasses;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class ViewEventsPageViewModel : ViewModelBase
{
    private int _currentPageIndex = 0;

    private const int CountPerPage = 10;
    public ObservableCollection<EventDataTemplate> AllEvents { get; } = new();

    public ObservableCollection<EventDataTemplate> FilteredEvents { get; set; } = new();
    public ObservableCollection<EventDataTemplate> PagedEvents { get; set; } = new();
    public int CurrentPage => _currentPageIndex + 1;
    
    public bool IsEmployee => App.SessionManager.ActiveUser.GetType() == typeof(Employee);
    
    public int TotalPages => (int)Math.Ceiling((double)FilteredEvents.Count / CountPerPage); //Change from AllEvents to FilteredEvents
    
    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }
    public ViewEventsPageViewModel()
    {
        LoadAllEvents();
        NextPageCommand = new RelayCommand(() => Navigate(_currentPageIndex + 1), () => CurrentPage + 1 < TotalPages);
        PreviousPageCommand = new RelayCommand(() => Navigate(_currentPageIndex - 1), () => CurrentPage - 1 > 0);
        
        FilteredEvents = new ObservableCollection<EventDataTemplate>(AllEvents); //Remove this later
        Navigate(0);
    }

    private void Navigate(int pageIndex)
    {
        _currentPageIndex = pageIndex;
        PagedEvents.Clear();

        foreach (EventDataTemplate template in FilteredEvents.Skip(pageIndex * CountPerPage).Take(CountPerPage)) //Change to Filtered Result
        {
            PagedEvents.Add(template);
        }
        
        OnPropertyChanged(nameof(CurrentPage));
        OnPropertyChanged(nameof(TotalPages));
        (NextPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
        (PreviousPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
    }

    private void LoadAllEvents()
    {
        List<Event> events = App.Context.Events.ToList();
        foreach (Event e in events)
        {
            string day = e.Date == null ? "None" : e.Date.ToString();
            string employee = e.Employee == null ? "None" : e.Employee.Name;
            string location = ViewMyEventsPageViewModel.GetLocation(e);
            string status = Regex.Replace(e.Status.ToString(), "(?<!^)([A-Z])", " $1");
            string cost = e.EmployeeId == null ? "Calculating..." : e.TotalCost() + "$";
            EventDataTemplate ed = new(e.Id, e.Client.Name, day, e.Task.Name, employee, status, location, cost,
                e.Description);
            if (e.GetType() == typeof(RemoteEvent))
            {
                RemoteEvent remoteEvent = (RemoteEvent)e;
                ed.IsRemote = true;
                ed.RemoteDistance = remoteEvent.RouteResult.Distance + "m";
                ed.RemoteDuration = remoteEvent.RouteResult.Duration;
            }
            AllEvents.Add(ed);
        }
    }
}