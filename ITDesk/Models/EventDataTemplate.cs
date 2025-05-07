using ITDesk.UserClasses;

namespace ITDesk.Models;

public class EventDataTemplate
{
    public string EventId { get; set; }
    public string Date { get; set; }
    public string TaskName { get; set; }
    public string EmployeeName { get; set; }
    public string Status { get; set; }
    public string Location { get; set; }
    public string Cost { get; set; }
    public string ClientName { get; set; }
    public bool IsRemote { get; set; }
    public string Description { get; set; }
    public string RemoteDuration { get; set; } = "N/A";
    public string RemoteDistance { get; set; } = "N/A";
    
    private bool isClient = App.SessionManager.ActiveUser.GetType() == typeof(Client);
    public string DisplayUserName => !isClient ? ClientName : EmployeeName;

    public EventDataTemplate(string eventId, string clientName, string date, string taskName, string employeeName, string status, string location, string cost, string description)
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
    }
}