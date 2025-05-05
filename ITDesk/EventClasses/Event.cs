using System.ComponentModel.DataAnnotations;
using ITDesk.DatabaseClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This is the class that is in charge of handling all the information related to a specific event
/// </summary>
public class Event
{
    [MaxLength(42)]
    public string Id { get; set; }
    public virtual bool IsLocal => true;
    [MaxLength(41), Required]
    public string TaskId { get; set; }
    public Task Task => db.Tasks.First(t => t.Id == TaskId);
    [MaxLength(5)]
    public string? EmployeeId { get; set; }
    public Employee? Employee => db.Employees.FirstOrDefault(e => e.Id == EmployeeId);
    [Required, MaxLength(5)]
    public string ClientId { get; set; }
    public Client Client => db.Clients.First(client => client.Id == ClientId);
    public List<string>? ResourceIds { get; set; } = new();
    private List<Resource>? _resources;

    public List<Resource>? Resources
    {
        get
        {
            return db.Resources.Where(r => r.Events.Contains(this)).ToList();
        }
        set
        {
            _resources = value;
        }
    }

    public string Description { get; set; } = null!;
    
    [MaxLength(45)]
    public string? WorkTimeId { get; set; }
    public WorkTime? Date => db.WorkTime.FirstOrDefault(w => w.Id == WorkTimeId);
    [Required]
    public Status Status { get; set; }

    protected ITDeskContext db;

    
    /// <summary>
    /// Creates a new Event with the basic needed info for a local event
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="clientId">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The clients description on the issue at hand</param>
    public Event(ITDeskContext context, string clientId, string taskid, string description, string status)
    {
        db = context;
        Id = $"Event_{Guid.NewGuid()}";
        ClientId = clientId;
        TaskId = taskid;
        Description = description;
        Status = SetStatus(status);
    }

    public Event(ITDeskContext context, string clientId, string taskid, string description, string status, string employeeId, string dateId, List<string>? resources)
    {
        db = context;
        Id = $"Event_{Guid.NewGuid()}";
        ClientId = clientId;
        TaskId = taskid;
        Description = description;
        Status = SetStatus(status);
        EmployeeId = employeeId;
        WorkTimeId = dateId;
        ResourceIds = resources;
    }

    /// <summary>
    /// This is only used to allow the jsonconverter to work and avoid a stack overflow
    /// </summary>
    [JsonConstructor]
    public Event()
    {
        
    }

    /// <summary>
    /// Complete clone of an event
    /// </summary>
    /// <param name="source">The event to copy</param>
    public Event(Event source)
    {
        Id = source.Id;
        ClientId = source.ClientId;
        TaskId = source.TaskId;
        Description = source.Description;
        Status = source.Status;
        EmployeeId = source.EmployeeId;
        WorkTimeId = source.WorkTimeId;
        ResourceIds = source.ResourceIds;
    }
    /// <summary>
    /// Generates a easily readable string for the user representing this Event
    /// </summary>
    /// <returns>A neatly formated string dependent on locality</returns>
    public override string ToString()
    {
        string resources = "";
        if (Resources == null)
            resources = "None";
        else if (Resources.Count > 0)
        {
            resources = "";
            for (int i = 0; i < Resources.Count() - 1; i++)
            {
                resources += Resources[i].Name + ", ";
            }

            resources += Resources[Resources.Count() - 1].Name;
        }
        string dateString = Date == null ? "" : Date.ToString();
        string print =$"------ {Status} Event ------\n" + 
                      $"\tId: {Id}\n" +
                      $"\tDate: {dateString}\n" +
                      $"\tClient: {Client}\n" +
                      $"\tEmployee: {Employee}\n" +
                      $"\tTask Type: {Task.Name}\n" +
                      $"\tPayment Type: {Task.PaymentType}\n" +
                      $"\tResources: {resources}\n" +
                      $"\tDescription: {Description}"; 
        return print;
    }

    /// <summary>
    /// This method is used to set the status of an event from a given string
    /// </summary>
    /// <param name="status">The desired status as a string</param>
    /// <returns>The desired status as Status type</returns>
    /// <exception cref="ArgumentException">If the desired status could not be located</exception>
    private Status SetStatus(string status)
    {
        foreach (Status s in Enum.GetValues(typeof(Status)))
        {
            if (s.ToString() == status)
                return s;
        }
        throw new ArgumentException($"{status} is not a valid status");
    }

    public virtual double TotalCost()
    {
        SetTaskLength();
        double cost = Task.CalculateCost();
        return Math.Round(cost + (cost * 0.15), 2);
    }

    /// <summary>
    /// Sets the length of the task in accordance with the length of the date
    /// </summary>
    protected void SetTaskLength()
    {
        if (EmployeeId == null) return;
        Task.Hours = Date.EndTime.Subtract(Date.StartTime).TotalHours;
    }
}