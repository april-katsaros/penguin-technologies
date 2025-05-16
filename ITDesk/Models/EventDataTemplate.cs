using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDesk.Models;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to store information about an event
/// Used for views as a data template
/// </summary>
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

    /// <summary>
    /// Constructor for the event data template
    /// </summary>
    /// <param name="eventId">The id of the event</param>
    /// <param name="clientName">The name of the client</param>
    /// <param name="date">The date of the event</param>
    /// <param name="taskName">The name of the task</param>
    /// <param name="employeeName">The name of the employee</param>
    /// <param name="status">The status of the event</param>
    /// <param name="location">The location of the event</param>
    /// <param name="cost">The cost of the event</param>
    /// <param name="description">The description of the event</param>
    /// <param name="themeTextColour">The text colour of the chosen theme</param>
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

    /// <summary>
    /// Shows all the resources associated with the event in a string
    /// </summary>
    /// <returns>The list of resources as a string</returns>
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