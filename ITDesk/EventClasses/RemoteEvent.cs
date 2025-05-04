using System.ComponentModel.DataAnnotations;
using ITDesk.DatabaseClasses;
using Newtonsoft.Json;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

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
    
    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status, string employee, string dateId, List<string> resources) : base(context, client, taskid, description, status, employee, dateId, resources)
    {
        Location = location;
        RouteResult = GetRoute().GetAwaiter().GetResult();
    }

    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status) : base(context, client,
        taskid, description, status)
    {
        Location = location;
        RouteResult = GetRoute().GetAwaiter().GetResult();
    }
    
    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status, string employee, string dateId, List<string> resources, MapsApi.RouteResult routeResult) : base(context, client, taskid, description, status, employee, dateId, resources)
    {
        Location = location;
        RouteResult = routeResult;
    }

    public RemoteEvent(ITDeskContext context, string client, string taskid, string description, string location, string status, MapsApi.RouteResult routeResult) : base(context, client,
        taskid, description, status)
    {
        Location = location;
        RouteResult = routeResult;
    }
    
    public RemoteEvent(){}
    
    /// <summary>
    /// Gets the RouteResult based on an events location
    /// </summary>
    /// <returns>A RouteResult</returns>
    /// <exception cref="Exception">In case a route is not found</exception>
    private async Task<MapsApi.RouteResult> GetRoute()
    {
        MapsApi.RouteResult? result;
        MapsApi api = new MapsApi();
        string origin = Location;
        result = await api.GetRouteResults(origin);
        if (result is null || result.Distance == 0)
            throw new Exception("Missing route results");
        result.RemoteEventId = this.Id;
        db.RouteResults.Add(result);
        return result;
    }

    public override double TotalCost()
    {
        SetTaskLength();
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
                double totalDistance = (RouteResult.Distance * 2) / 1000; //The total distance we have to go in km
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

    public override string ToString()
    {
        return base.ToString() + $"\n\tAddress: {Location}\n\tDuration: {RouteResult.Duration}\n\tDistance: {RouteResult.Distance}m";
    }
}