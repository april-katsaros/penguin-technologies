using System.ComponentModel.DataAnnotations;
using ITDesk.DatabaseClasses;
using Newtonsoft.Json;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore;

namespace ITDesk.EventClasses;

public class RemoteEvent : Event
{
    public override bool IsLocal => false;
    private MapsApi.RouteResult _routeResult;

    [Required]
    public MapsApi.RouteResult RouteResult
    {
        get { return db.RouteResults.First(r => r.RemoteEventId == this.Id); }
        private set => _routeResult = value;
    }
    
    [Required]
    public string Location { get; set; } = null!;
    
    /// <summary>
    /// Constructor used to create a remote event with all of the fields filled
    /// </summary>
    /// <param name="context">The database context</param>
    /// <param name="client">The id of the client that is currently logged in</param>
    /// <param name="taskid">The id of the task that will be associated with this event</param>
    /// <param name="description">The description of the event</param>
    /// <param name="location">The location of the event</param>
    /// <param name="status">The status of the event</param>
    /// <param name="employee">The id of the employee that will be assigned to the event</param>
    /// <param name="dateId">The id of the work time associated with the event</param>
    /// <param name="resources">The list of resources that will be associated with the event</param>
    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status, string employee, string dateId, List<string> resources) : base(context, client, taskid, description, status, employee, dateId, resources)
    {
        Location = location;
    }

    /// <summary>
    /// Constructor used to create a remote event with some of the fields filled
    /// </summary>
    /// <param name="context">The database context</param>
    /// <param name="client">The id of the client that is currently logged in</param>
    /// <param name="taskid">The id of the task that will be associated with this event</param>
    /// <param name="description">The description of the event</param>
    /// <param name="location">The location of the event</param>
    /// <param name="status">The status of the event</param>
    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status) : base(context, client,
        taskid, description, status)
    {
        Location = location;
    }
    
    /// <summary>
    /// Constructor that has all the fields used to create a remote event taking in a route result
    /// </summary>
    /// <param name="context">The database context</param>
    /// <param name="client">The id of the client that is currently logged in</param>
    /// <param name="taskid">The id of the task that will be associated with this event</param>
    /// <param name="description">The description of the event</param>
    /// <param name="location">The location of the event</param>
    /// <param name="status">The status of the event</param>
    /// <param name="employee">The id of the employee that will be assigned to the event</param>
    /// <param name="dateId">The id of the work time associated with the event</param>
    /// <param name="resources">The list of resources that will be associated with the event</param>
    /// <param name="routeResult">The route result of the event</param>
    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status, string employee, string dateId, List<string> resources, MapsApi.RouteResult routeResult) : base(context, client, taskid, description, status, employee, dateId, resources)
    {
        Location = location;
        RouteResult = routeResult;
    }

    /// <summary>
    /// Constructor that has some of the fields used to create a remote event taking in a route result
    /// </summary>
    /// <param name="context">The database context</param>
    /// <param name="client">The id of the client that is currently logged in</param>
    /// <param name="taskid">The id of the task that will be associated with this event</param>
    /// <param name="description">The description of the event</param>
    /// <param name="location">The location of the event</param>
    /// <param name="status">The status of the event</param>
    /// <param name="routeResult">The route result of the event</param>
    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status, MapsApi.RouteResult routeResult) : base(context, client,
        taskid, description, status)
    {
        Location = location;
        RouteResult = routeResult;
    }
    
    /// <summary>
    /// Default constructor needed for EF
    /// </summary>
    public RemoteEvent() { }
    
    /// <summary>
    /// Calculates the total cost of the event
    /// </summary>
    /// <returns>The total cost of the event</returns>
    public override double TotalCost()
    {
        double cost = Task.CalculateCost();
        cost += CostRemote();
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
    protected virtual double CostRemote()
    {
        double driveFee = 5; //Because we love to take from others
        //Add way to check resource list and if a car is not present then just break;
        
        if (Resources is null || Resources.Any() == false) return driveFee;
        foreach (var resource in Resources)
        {
            if (resource.GetType() == typeof(CarResource))
            {
                CarResource car = (CarResource)resource;
                double totalDistance = (double)RouteResult.Distance * 2 / 1000; //The total distance we have to go in km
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
    /// Returns a string representation that is specific to a remote event
    /// </summary>
    /// <returns>String representation that is specific to a remote event</returns>
    public override string ToString()
    {
        return $"\n\tAddress: {Location}\n\tDuration: {RouteResult.Duration}\n\tDistance: {RouteResult.Distance}m";
    }

    /// <summary>
    /// This class is used to get a route result
    /// </summary>
    public static class GetARoute
    {
        /// <summary>
        /// Gets the RouteResult based on an events location
        /// </summary>
        /// <returns>A RouteResult</returns>
        /// <exception cref="Exception">In case a route is not found</exception>
        public static async Task<MapsApi.RouteResult> GetRoute(string origin, string id)
        {
            MapsApi.RouteResult? result;
            MapsApi api = new MapsApi();
            result = await api.GetRouteResults(origin);
            if (result is null || result.Distance == 0)
                throw new Exception("Missing route results");
            result.RemoteEventId = id;
            return result;
        }
    }
}