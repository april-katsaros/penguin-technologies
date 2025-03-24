namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This is the class that is in charge of handling all the information related to a specific event
/// </summary>
public class Event
{
    private readonly string _id;
    public string Id => _id;
    private readonly bool _isLocal;
    public bool IsLocal => _isLocal;
    private readonly Task _task;
    public Task Task => _task;
    public User? Employee { get; set; }
    private readonly User _client;
    public User Client => _client;
    public List<Resource> Resources { get; set; }
    
    private readonly string _description;
    public string Description => _description;
    
    
    
    private readonly string _location;
    public string Location => _location;
    public WorkTime Date { get; set; }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specifications
    /// Automatically sets _location to our headquarters and IsLocal to true 
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The clients description on the issue at hand</param>
    public Event(string id, User client, Task task, string description)
    {
        if (client.GetType() != typeof(Client)) throw new ArgumentException("The User must be a client");
        _id = id;
        _client = client;
        _task = task;
        _description = description;
        _location = "3040 Sherbrooke St W, Montreal, Quebec H3Z 1A4";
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
    public Event(string id, User client, Task task, string description, string location)
    {
        if (client.GetType() != typeof(Client)) throw new ArgumentException("The User must be a client");
        _id = id;
        _client = client;
        _task = task;
        _description = description;
        _location = location;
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
        return "------ Event ------" +
               "Id: " + Id +
               "Date: " + Date +
               "Client: " + Client.Username +
               "Employee: " + Employee.Username +
               "Address: " + Location +
               "Task Type: " + Task.Name +
               "Payment Type: " + Task.PaymentType +
               "Resources: " + resources +
               "Description: " + Description;
    }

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
}