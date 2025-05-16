using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.ResourceClasses;
using Tmds.DBus.Protocol;

namespace ITDesk.ViewModels;

public partial class ViewMarkEventAsActivePageViewModel : ViewModelBase
{
    [ObservableProperty] 
    private EventDataTemplate _currentEvent;
    
    private static readonly int CURRENT_YEAR = DateTimeOffset.Now.Year;
    
    public IBrush BorderColour => ViewModelNavigator.Instance.GetDarkened("Content");
    
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitMarkEventCommand))]
    private DateTimeOffset _date = DateTimeOffset.Now;

    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitMarkEventCommand))]
    private TimeSpan _startTime =
        new (DateTimeOffset.Now.Hour, DateTimeOffset.Now.Minute, DateTimeOffset.Now.Second);
    
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitMarkEventCommand))]
    private TimeSpan _endTime =
        new (DateTimeOffset.Now.Hour, DateTimeOffset.Now.Minute, DateTimeOffset.Now.Second);
    public ObservableCollection<string> ResourceList { get; } = new();
    public ObservableCollection<string> SelectedResources { get; } = new();
    
    private List<string> _selectedResourceIds = new();

    [ObservableProperty] private string _messageBox;
    [ObservableProperty] private IBrush _messageColour;
    
    [ObservableProperty] private SolidColorBrush _themeTextColour;
    
    [ObservableProperty]
    private bool _visibleMessage = false;
    
    public ViewMarkEventAsActivePageViewModel(EventDataTemplate currentEvent)
    {
        CurrentEvent = currentEvent;
        GetResources();
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }
    
    private bool CanSubmit()
    {
        bool timeIsFuture = Date.Year >= DateTimeOffset.Now.Year &&
                            Date.Month >= DateTimeOffset.Now.Month &&
                            Date.Day >= DateTimeOffset.Now.Day;
        bool endAfterStart = StartTime < EndTime;
        return timeIsFuture && endAfterStart;
    }
    
    [RelayCommand (CanExecute=nameof(CanSubmit))]
    private void SubmitMarkEvent()
    {
        SetSelectedResourceIds();
        try
        {
            DateTime start = new DateTime(CURRENT_YEAR, Date.Month, Date.Day, StartTime.Hours, StartTime.Minutes,
                StartTime.Seconds);
            DateTime end = new DateTime(CURRENT_YEAR, Date.Month, Date.Day, EndTime.Hours, EndTime.Minutes,
                EndTime.Seconds);
            WorkTime dayOfEvent = new WorkTime(start, end);
            App.EventManager.MarkEventAsActive(App.SessionManager.ActiveUser, CurrentEvent.EventId,
                _selectedResourceIds, dayOfEvent);
            ViewModelNavigator.Instance.NavigateTo(new ViewEventsPageViewModel());
        }
        catch (Exception ex)
        {
            MessageBox = ex.Message;
            MessageColour = Brushes.Red;
        }
        VisibleMessage = true;
    }

    private void SetSelectedResourceIds()
    {
        _selectedResourceIds.Clear();
        foreach (string unparsedresourceId in SelectedResources)
        {
            string parsedResourceId = unparsedresourceId.Split(':')[1];
            _selectedResourceIds.Add(parsedResourceId);
        }
    }
    
    private void GetResources()
    {
        ResourceList.Clear();
        List<Resource> resources = App.Context.Resources.ToList();
        foreach (Resource resource in resources)
        {
            string content = $"{resource.Name}:{resource.Id}";
            ResourceList.Add(content);
        }
    }
}