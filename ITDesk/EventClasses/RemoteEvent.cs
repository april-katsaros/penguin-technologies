using Newtonsoft.Json;
using ITDesk.ResourceClasses;

namespace ITDesk.EventClasses;

public class RemoteEvent : Event
{
    public override bool IsLocal => false;
    
    [JsonProperty]
    private MapsApi.RouteResult _routeResult;
    public MapsApi.RouteResult RouteResult => _routeResult;
    
    [JsonProperty]
    private readonly string? _location;
    public string? Location => _location;
    
    public RemoteEvent(string id, string client, Task task, string description, string location, string status, string employee, WorkTime date, List<string>? resources) : base(id, client, task, description, status, employee, date, resources)
    {
        _location = location;
        _routeResult = GetRoute().GetAwaiter().GetResult();
    }

    public RemoteEvent(string id, string client, Task task, string description, string location, string status) : base(id, client,
        task, description, status)
    {
        _location = location;
        _routeResult = GetRoute().GetAwaiter().GetResult();
    }
    
    public RemoteEvent(string id, string client, Task task, string description, string location, string status, string employee, WorkTime date, List<string>? resources, MapsApi.RouteResult routeResult) : base(id, client, task, description, status, employee, date, resources)
    {
        _location = location;
        _routeResult = routeResult;
    }

    public RemoteEvent(string id, string client, Task task, string description, string location, string status, MapsApi.RouteResult routeResult) : base(id, client,
        task, description, status)
    {
        _location = location;
        _routeResult = routeResult;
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

    public override double TotalCost(ResourceManager rm)
    {
        SetTaskLength();
        double cost = Task.CalculateCost();
        cost += CostRemote(rm);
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

    public override string ToString()
    {
        return base.ToString() + $"\n\tAddress: {Location}\n\tDuration: {_routeResult.Duration}\n\tDistance: {_routeResult.Distance}m";
    }
}