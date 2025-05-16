using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDesk.Models;

public partial class EventDataTemplate : ObservableObject
{
    [ObservableProperty]
    private string _eventId;
    [ObservableProperty] 
    private string _date;
    [ObservableProperty]
    private string _taskName;
    [ObservableProperty]
    private string _employeeName;
    [ObservableProperty]
    private string _status;
    [ObservableProperty]
    private string _location;
    [ObservableProperty]
    private string _cost;
    [ObservableProperty]
    private string _clientName;
    [ObservableProperty]
    private bool _isRemote;
    [ObservableProperty]
    private string _description;
    [ObservableProperty]
    private List<string> _resources;
    [ObservableProperty]
    private string _remoteDuration = "N/A";
    [ObservableProperty]
    private string _remoteDistance = "N/A";

    [ObservableProperty] 
    public SolidColorBrush _themeTextColour;
    public bool HasResources => Resources.Any();
    public string ResourcesList => ResourceList();
    
    private bool _isClient = App.SessionManager.ActiveUser.GetType() == typeof(Client);
    public string DisplayUserName => !_isClient ? ClientName : EmployeeName;
    public bool CanMark => EmployeeName == "" && Status == "To Do";

    public EventDataTemplate(string eventId, string clientName, string date, string taskName, string employeeName, string status, string location, string cost, string description, SolidColorBrush themeTextColour)
    {
        EventId = eventId;
        Date = date;
        TaskName = taskName;
        EmployeeName = employeeName;
        Status = status;
        Location = location;
        Cost = cost;
        ClientName = clientName;
        Description = description;
        IsRemote = false;
        Resources = new();
        _themeTextColour = themeTextColour;
    }

    public string ResourceList()
    {
        if (!HasResources)
            return string.Empty;
        string list = "";
        for (int i = 0; i < Resources.Count - 1; i++)
            list += Resources[i] + ", ";
        list += Resources[Resources.Count - 1];
        return list;
    }
}