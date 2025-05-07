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
    public ObservableCollection<EventDataTemplate> AllEvents { get; }
    
    public ObservableCollection<EventDataTemplate> FilteredEvents { get; set; }
    public ObservableCollection<EventDataTemplate> PagedEvents { get; set; } = new();
    public int CurrentPage => _currentPageIndex + 1;
    
    public int TotalPages => (int)Math.Ceiling((double)AllEvents.Count / CountPerPage); //Change from AllEvents to FilteredEvents
    
    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }
    public ViewEventsPageViewModel()
    {
        LoadAllEvents();
        NextPageCommand = new RelayCommand(() => Navigate(_currentPageIndex + 1), () => CurrentPage < TotalPages - 1);
        PreviousPageCommand = new RelayCommand(() => Navigate(_currentPageIndex - 1), () => CurrentPage > 0);
    }

    private void Navigate(int pageIndex)
    {
        _currentPageIndex = pageIndex;
        PagedEvents.Clear();

        foreach (EventDataTemplate template in AllEvents.Skip(pageIndex * CountPerPage).Take(CountPerPage)) //Change to Filtered Result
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
        foreach (Event e in App.Context.Events)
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