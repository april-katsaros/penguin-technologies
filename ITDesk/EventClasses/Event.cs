using ITDesk.ResourceClasses;
using Newtonsoft.Json;

namespace ITDesk.EventClasses;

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
    public Task Task { get; set; }
    public string? Employee { get; set; }
    [JsonProperty]
    private readonly string _client;
    public string Client => _client;
    public List<string>? Resources { get; set; }
    [JsonProperty]
    private readonly string _description;
    public string Description => _description;
    [JsonProperty]
    private readonly string? _location;
    public string? Location => _location;
    public WorkTime? Date { get; set; }
    public Status Status { get; set; }
    [JsonProperty]
    private MapsApi.RouteResult? _routeResult;
    public MapsApi.RouteResult? RouteResult => _routeResult;

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specifications
    /// Automatically sets _location to our headquarters and IsLocal to true 
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The clients description on the issue at hand</param>
    /// <param name="status">The status as a string of the event</param>
    public Event(string id, string client, Task task, string description, string status)
    {
        _id = id;
        _client = client;
        Task = task;
        _description = description;
        _location = "3040 Sherbrooke St W, Montreal, Quebec H3Z 1A4";
        Status = SetStatus(status);
        _isLocal = true;
        Date = new WorkTime(DateTime.Today.AddHours(9), DateTime.Today.AddHours(17)); 
    }
    
    /// <summary>
    /// Creates a new Event with the basic needed info for a local event
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The clients description on the issue at hand</param>
    public Event(string id, string client, Task task, string description)
    {
        _id = id;
        _client = client;
        Task = task;
        _description = description;
        _location = "3040 Sherbrooke St W, Montreal, Quebec H3Z 1A4";
        Status = Status.ToDo;
        _isLocal = true;
        Date = new WorkTime(DateTime.Today.AddHours(9), DateTime.Today.AddHours(17)); 
    }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specifications
    /// For an event that takes place at headquarters and already has an employee assigned
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The description of the issue at hand</param>
    /// <param name="status">The status as a string of the event</param>
    /// <param name="employee">The employee associated with this event</param>
    /// <param name="date">The Worktime for the event to take place</param>
    /// <param name="resources">The list of resources</param>
    public Event(string id, string client, Task task, string description, string status, string employee, WorkTime date, List<string> resources)
    {
        _id = id;
        _client = client;
        Task = task;
        _description = description;
        _location = "3040 Sherbrooke St W, Montreal, Quebec H3Z 1A4";
        Status = SetStatus(status);
        Employee = employee;
        Date = date;
        SetTaskLength();
        Resources = resources;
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
    /// <param name="resources">The list of needed resources</param>
    public Event(string id, string client, Task task, string description, string location, string status, string employee, WorkTime date, List<string> resources)
    {
        _id = id;
        _client = client;
        Task = task;
        _description = description;
        _location = location;
        Status = SetStatus(status);
        Employee = employee;
        Date = date;
        SetTaskLength();
        Resources = resources;
        _isLocal = false;
        _routeResult = GetRoute().GetAwaiter().GetResult();
    }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specification
    /// Meant for an event that will not take place at headquarters and that has an assigned employee
    /// With no resources needed
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The description of the issue at hand</param>
    /// <param name="location">The location the client requests the task be completed</param>
    /// <param name="status">The status as a string of the event</param>
    /// <param name="employee">The employee associated with this event</param>
    /// <param name="date">The Worktime for the event to take place</param>
    public Event(string id, string client, Task task, string description, string location, string status, string employee, WorkTime date)
    {
        _id = id;
        _client = client;
        Task = task;
        _description = description;
        _location = location;
        Status = SetStatus(status);
        Employee = employee;
        Date = date;
        SetTaskLength();
        _isLocal = false;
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
    public Event(string id, string client, Task task, string description, string location, string status)
    {
        _id = id;
        _client = client;
        Task = task;
        _description = description;
        _location = location;
        Status = SetStatus(status);
        _isLocal = false;
        _routeResult = GetRoute().GetAwaiter().GetResult();
        Date = new WorkTime(DateTime.Today.AddHours(9), DateTime.Today.AddHours(17)); 
    }

    /// <summary>
    /// This is only used to allow the jsonconverter to work and avoid a stack overflow
    /// </summary>
    [JsonConstructor]
    public Event()
    {
        
    }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specification
    /// Meant for an event that has all specifications and is not local
    /// </summary>
    /// <param name="id">The id of the event</param>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The description of the issue at hand</param>
    /// <param name="location">The location the client requests the task be completed</param>
    /// <param name="status">The status as a string of the event</param>
    /// <param name="employee">The assigned employee</param>
    /// <param name="time">The worktime of the event</param>
    /// <param name="resources">The neeeded resources</param>
    /// <param name="routeResult">The route of the event</param>
    public Event(string id, string client, Task task, string description, string location, string status, 
        string employee, WorkTime time, List<string> resources, MapsApi.RouteResult routeResult)
    {
        _id = id;
        _client = client;
        Task = task;
        _description = description;
        _location = location;
        Status = SetStatus(status);
        Employee = employee;
        Date = time;
        SetTaskLength();
        Resources = resources;
        _isLocal = false;
        _routeResult = routeResult;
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
                      $"\tAddress: {Location}\n" +
                      $"\tTask Type: {Task.Name}\n" +
                      $"\tPayment Type: {Task.PaymentType}\n" +
                      $"\tResources: {resources}\n" +
                      $"\tDescription: {Description}";
        if (_isLocal)
            return print;
        if (_routeResult == null)
            _routeResult = GetRoute().GetAwaiter().GetResult();
        return print + $"\n\tDuration: {_routeResult.Duration}\n\tDistance: {_routeResult.Distance}m";
    }

    /// <summary>
    /// This is the method that will get the total cost of the event
    /// This includes taxes as well as gas cost if the event will not be held at headquarters
    /// When adding database we can change this to use the resourcelist instead of resourcemanager
    /// </summary>
    /// <returns>A double representing the cost</returns>
    public double TotalCost(ResourceManager rm)
    {
        SetTaskLength();
        double cost = Task.CalculateCost();
        if (!IsLocal)
        {
            cost += CostRemote(rm);
        }
        return Math.Round(cost + (cost * 0.15), 2);
    }

    /// <summary>
    /// The logic behind calculating the additional cost of an event that takes place away from headquarters
    /// When adding database we can change this to use the resourcelist instead of resourcemanager
    /// </summary>
    /// <param name="rm">The resourceManager</param>
    /// <returns>The fee for the drive</returns>
    /// <exception cref="NullReferenceException">If a location is not provided then we should not be able to calculate for a remote event</exception>
    /// <exception cref="Exception">If the amount of gas we need for the trip exceeds the gas in the car</exception>
    private double CostRemote(ResourceManager rm)
    {
        if (_location is null)
            throw new NullReferenceException("No location for not local event");
        if (_routeResult is null)
            _routeResult = GetRoute().GetAwaiter().GetResult();
        double driveFee = 5; //Because we love to take from others
        //Add way to check resource list and if a car is not present then just break;
        if (Resources is null) return driveFee;
        foreach (var resource in Resources)
        {
            var res = rm.GetResource(resource);
            if (res is not null && res.GetType() == typeof(CarResource))
            {
                CarResource car = (CarResource)res;
                double totalDistance = (_routeResult.Distance * 2) / 1000; //The total distance we have to go in km
                double fullTank = car.AvailableGas; //The gas before we use it
                double gasToFill = car.GasConsumption * totalDistance; //Litres the drive will take from the car
                if (gasToFill > fullTank)
                    throw new Exception("Car does not have enough gas");
                double? gasCost = car.GetGasCost() / 100; //from cents to dollars
                driveFee += gasToFill * gasCost.GetValueOrDefault(1.5);
            }
        }
        return driveFee;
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

    /// <summary>
    /// Gets the RouteResult based on an events location
    /// </summary>
    /// <returns>A RouteResult</returns>
    /// <exception cref="Exception">In case a route is not found</exception>
    private async Task<MapsApi.RouteResult> GetRoute()
    {
        if(_location == null)
            throw new NullReferenceException("No location provided");
        MapsApi.RouteResult? result;
        MapsApi api = new MapsApi();
        string origin = _location;
        result = await api.GetRouteResults(origin);
        if (result is null || result.Distance == 0)
            throw new Exception("Missing route results");
        return result;
    }

    /// <summary>
    /// Sets the length of the task in accordance with the length of the date
    /// </summary>
    private void SetTaskLength()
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