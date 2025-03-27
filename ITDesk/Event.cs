using Newtonsoft.Json;

namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This is the class that is in charge of handling all the information related to a specific event
/// </summary>
public class Event
{
    [JsonProperty]
    private readonly string _id;
    public string Id => _id;
    [JsonProperty]
    private readonly bool _isLocal;
    public bool IsLocal => _isLocal;
    [JsonProperty]
    private readonly Task _task;
    public Task Task => _task;
    public User? Employee { get; set; }
    [JsonProperty]
    private readonly User _client;
    public User Client => _client;
    public List<Resource> Resources { get; set; }
    [JsonProperty]
    private readonly string _description;
    public string Description => _description;
    [JsonProperty]
    private readonly string _location;
    public string Location => _location;
    public WorkTime Date { get; set; }
    public Status Status { get; set; }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specifications
    /// Automatically sets _location to our headquarters and IsLocal to true 
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The clients description on the issue at hand</param>
    /// <param name="status">The status as a string of the event</param>
    /// <exception cref="ArgumentException">In case the type of client is not Client, this exception will be thrown</exception>
    public Event(string id, User client, Task task, string description, string status)
    {
        if (client.GetType() != typeof(Client)) throw new ArgumentException("The User must be a client");
        _id = id;
        _client = client;
        _task = task;
        _description = description;
        _location = "3040 Sherbrooke St W, Montreal, Quebec H3Z 1A4";
        Status = SetStatus(status);
        _isLocal = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The description of the issue at hand</param>
    /// <param name="location">The location the client requests the task be completed</param>
    /// <param name="status">The status as a string of the event</param>
    /// <param name="employee">The employee associated with this event</param>
    /// <param name="date">The Worktime for the event to take place</param>
    /// <exception cref="ArgumentException">In case the type of client is not Client or employee is not Employee type, this exception will be thrown</exception>
    public Event(string id, User client, Task task, string description, string status, Employee employee, WorkTime date)
    {
        if (client.GetType() != typeof(Client)) throw new ArgumentException("The User must be a client");
        if (employee.GetType() != typeof(Employee)) throw new ArgumentException("The Employee must be a employee");
        _id = id;
        _client = client;
        _task = task;
        _description = description;
        _location = "3040 Sherbrooke St W, Montreal, Quebec H3Z 1A4";
        Status = SetStatus(status);
        Employee = employee;
        Date = date;
        _isLocal = true;
    }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specification
    /// Meant for an event that will not take place at headquarters and that has an assigned employee
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The description of the issue at hand</param>
    /// <param name="location">The location the client requests the task be completed</param>
    /// <param name="status">The status as a string of the event</param>
    /// <param name="employee">The employee associated with this event</param>
    /// <param name="date">The Worktime for the event to take place</param>
    /// <exception cref="ArgumentException">In case the type of client is not Client or employee is not Employee type, this exception will be thrown</exception>
    public Event(string id, User client, Task task, string description, string location, string status, Employee employee, WorkTime date)
    {
        if (client.GetType() != typeof(Client)) throw new ArgumentException("The User must be a client");
        if (employee.GetType() != typeof(Employee)) throw new ArgumentException("The Employee must be a employee");
        _id = id;
        _client = client;
        _task = task;
        _description = description;
        _location = location;
        Status = SetStatus(status);
        Employee = employee;
        Date = date;
        _isLocal = true;
    }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specification
    /// Meant for an event that will not take place at headquarters
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The description of the issue at hand</param>
    /// <param name="location">The location the client requests the task be completed</param>
    /// <param name="status">The status as a string of the event</param>
    /// <exception cref="ArgumentException">In case the type of client is not Client, this exception will be thrown</exception>
    public Event(string id, User client, Task task, string description, string location, string status)
    {
        if (client.GetType() != typeof(Client)) throw new ArgumentException("The User must be a client");
        _id = id;
        _client = client;
        _task = task;
        _description = description;
        _location = location;
        Status = SetStatus(status);
        _isLocal = false;
    }

    /// <summary>
    /// Generates a easily readable string for the user representing this Event
    /// </summary>
    /// <returns>A neatly formated string</returns>
    public override string ToString()
    {
        string resources = "";
        if (Resources.Count > 0)
        {
            for (int i = 0; i < Resources.Count() - 1; i++)
            {
                resources += Resources[i].Name + ", ";
            }

            resources += Resources[Resources.Count() - 1].Name;
        }

        return
            $"------ Event ------\n" +
            $"Id: {Id}\n" +
            $"Date: {Date.StartTime}-{Date.EndTime}\n" +
            $"Client: {Client}\n" +
            $"Employee: {Employee.Username}\n" +
            $"Address: {Location}\n" +
            $"Task Type: {Task.Name}\n" +
            $"Payment Type:{Task.PaymentType}\n" +
            $"Resources: {resources}\n" +
            $"Description: {Description}";
    }

    /// <summary>
    /// This is the method that will get the total cost of the event
    /// This includes taxes as well as gas cost if the event will not be held at headquarters
    /// </summary>
    /// <returns>A double representing the cost</returns>
    public double TotalCost()
    {
        double cost = _task.CalculateCost();
        if (!IsLocal)
        {
            // Use google maps api to get distance then Tins api to get gas price and calculate the cost in gas
            // add it to cost
        }
        return cost + (cost * 0.15);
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
}