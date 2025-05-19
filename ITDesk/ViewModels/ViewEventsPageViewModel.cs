using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.EventClasses;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the view events page
/// </summary>
public partial class ViewEventsPageViewModel : ViewModelBase
{
    private int _currentPageIndex = 0;

    private const int CountPerPage = 10;
    public ObservableCollection<EventDataTemplate> AllEvents { get; } = new();
    public IBrush BorderColour => ViewModelNavigator.Instance.GetDarkened("Content");

    public ObservableCollection<EventDataTemplate> FilteredEvents { get; set; } = new();
    public ObservableCollection<EventDataTemplate> PagedEvents { get; set; } = new();
    public int CurrentPage => _currentPageIndex + 1;
    public bool IsEmployee => App.SessionManager.ActiveUser.GetType() == typeof(Employee);
    public int TotalPages => (int)Math.Ceiling((double)FilteredEvents.Count / CountPerPage);
    [ObservableProperty]
    private bool _filterByTimeFrame = false;
    [ObservableProperty]
    private DateTimeOffset _startFilter = DateTimeOffset.Now;
    [ObservableProperty]
    private DateTimeOffset _endFilter = DateTimeOffset.Now;
    [ObservableProperty]
    private string _selectedResourceFilter = "All";

    [ObservableProperty] private SolidColorBrush _themeTextColour;

    public ObservableCollection<string> ResourceFilterOptions { get; } = new()
    {
        "All", "Car Resource", "Cleaning Resource", "ToolKit Resource"
    };

    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }

    /// <summary>
    /// Constructor for the view events page view model
    /// Initializes the theme text colour, all events, filtered events, and pagination
    /// </summary>
    public ViewEventsPageViewModel()
    {
        LoadAllEvents();
        FilteredEvents = new ObservableCollection<EventDataTemplate>(AllEvents);
        NextPageCommand = new RelayCommand(() => Navigate(_currentPageIndex + 1), () => CurrentPage + 1 <= TotalPages);
        PreviousPageCommand = new RelayCommand(() => Navigate(_currentPageIndex - 1), () => CurrentPage - 1 > 0);
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();

        Navigate(0);
    }

    /// <summary>
    /// Navigates to the specified page index of the view events page
    /// </summary>
    /// <param name="pageIndex">The index of the page</param>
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

    /// <summary>
    /// Loads all events and adds them to the all events list
    /// Also generates a list of event data templates
    /// </summary>
    private void LoadAllEvents()
    {
        List<Event> events = App.Context.Events.ToList();
        List<EventDataTemplate> templates = GenerateList(events);
        foreach (var ed in templates)
        {
            AllEvents.Add(ed);
        }
    }

    /// <summary>
    /// Submits the filter
    /// </summary>
    [RelayCommand]
    private void SubmitFilter()
    {
        List<Event> resourceEvents = App.Context.Events.ToList();
        List<Event> timeEvents = resourceEvents;
        if (SelectedResourceFilter != "All")
        {
            resourceEvents = App.EventManager.ViewResourceEvents(App.SessionManager.ActiveUser, SelectedResourceFilter);
        }

        if (FilterByTimeFrame)
        {
            WorkTime wt = new WorkTime(StartFilter.DateTime, EndFilter.DateTime);
            timeEvents = App.EventManager.ViewEventsInDateRange(App.SessionManager.ActiveUser, wt);
        }

        List<Event> filtered = resourceEvents.Join(timeEvents,
            r => r.Id,
            t => t.Id,
            (r, t) => r).ToList();
        FilteredEvents.Clear();
        List<EventDataTemplate> templates = GenerateList(filtered);
        foreach (var f in templates)
        {
            FilteredEvents.Add(f);
        }

        Navigate(0);
    }

    /// <summary>
    /// Generates a list of event data templates
    /// </summary>
    /// <param name="events">The events</param>
    /// <returns>The list of event data templates</returns>
    private List<EventDataTemplate> GenerateList(List<Event> events)
    {
        List<EventDataTemplate> templates = new();
        foreach (Event e in events)
        {
            string day = e.Date == null ? "None" : e.Date.ToString();
            string employee = e.Employee == null ? "" : e.Employee.Name;
            string location = ViewMyEventsPageViewModel.GetLocation(e);
            string status = Regex.Replace(e.Status.ToString(), "(?<!^)([A-Z])", " $1");
            string cost = e.EmployeeId == null ? "Calculating..." : e.TotalCost() + "$";
            EventDataTemplate ed = new(e.Id, e.Client.Name, day, e.Task.Name, employee, status, location, cost,
                e.Description, ThemeTextColour);
            if (e.GetType() == typeof(RemoteEvent))
            {
                RemoteEvent remoteEvent = (RemoteEvent)e;
                ed.IsRemote = true;
                ed.RemoteDistance = remoteEvent.RouteResult.Distance + "m";
                ed.RemoteDuration = remoteEvent.RouteResult.Duration;
            }
            if (e.Resources is not null && e.Resources.Count > 0)
            {
                foreach (var r in e.Resources)
                    ed.Resources.Add(r.Name);
            }
            templates.Add(ed);
        }
        return templates;
    }

    /// <summary>
    /// Reloads the view events page
    /// </summary>
    public override void Reload()
    {
        LoadAllEvents();
        SelectedResourceFilter = "All";
        FilterByTimeFrame = false;
    }
}