using System.ComponentModel.DataAnnotations;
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
    public string Id { get; set; }
    public virtual bool IsLocal => true;
    public string TaskId { get; set; }
    [Required]
    public Task Task { get; set; } = null!;
    public Employee? Employee { get; set; }
    public string ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public List<string> ResourceIds { get {
        List<string> resourceIds = new();
        foreach (Resource r in Resources)
        {
            resourceIds.Add(r.Id);
        }
        return resourceIds;
    }}
    public List<Resource> Resources { get; set; } = new();
    public string Description { get; set; } = null!;
    
    public string? WorkTimeId { get; set; }
    public WorkTime? Date { get; set; }
    [Required]
    public Status Status { get; set; }

    
    /// <summary>
    /// Creates a new Event with the basic needed info for a local event
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The clients description on the issue at hand</param>
    public Event(string id, string client, Task task, string description, string status)
    {
        Id = id;
        ClientId = client;
        Task = task;
        Description = description;
        Status = SetStatus(status);
    }

    public Event(string id, string client, Task task, string description, string status, Employee employee, WorkTime date, List<Resource>? resources)
    {
        Id = id;
        ClientId = client;
        Task = task;
        Description = description;
        Status = SetStatus(status);
        Employee = employee;
        Date = date;
        Resources = resources;
    }

    /// <summary>
    /// This is only used to allow the jsonconverter to work and avoid a stack overflow
    /// </summary>
    [JsonConstructor]
    public Event()
    {
        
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
                resources += Resources[i] + ", ";
            }

            resources += Resources[Resources.Count() - 1];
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

    public virtual double TotalCost(ResourceManager rm)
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
        if (Task.GetType() == typeof(SetupTask))
        {
            SetupTask t = (SetupTask)Task;
            t.Hours = Date.EndTime.Subtract(Date.StartTime).TotalHours;
            return;
        }

        if (Task.GetType() == typeof(MaintenanceTask))
        {
            MaintenanceTask t = (MaintenanceTask)Task;
            t.Hours = Date.EndTime.Subtract(Date.StartTime).TotalHours;
        }
    }
}