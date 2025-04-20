using ITDesk;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// Needed to stop the gas price api from changing the outcome
/// </summary>
public class MoqRemoteEvent : RemoteEvent
{
    /// <summary>
    /// Overrides remote cost to get a predictable result
    /// </summary>
    /// <param name="rm">The resource manager</param>
    /// <returns>A double representing the additional cost</returns>
    protected override double CostRemote(ResourceManager rm)
    {
        double totalDistance = (RouteResult.Distance * 2) / 1000;
        return totalDistance + 5;
    }
    
    /// <summary>
    /// Basic constructor for the Moq
    /// </summary>
    /// <param name="client">The client</param>
    /// <param name="task">The task</param>
    /// <param name="description">The description</param>
    /// <param name="location">The location</param>
    /// <param name="status">The status</param>
    /// <param name="employee">The employee id</param>
    /// <param name="date">The date</param>
    /// <param name="resources">The resource</param>
    /// <param name="routeResult">The route result</param>
    public MoqRemoteEvent(string client, ITDesk.EventClasses.Task task, string description, string location, string status, string employee, WorkTime date, List<string> resources, MapsApi.RouteResult routeResult) : 
    base (client, task, description, location, status, employee, date, resources, routeResult)
    {}
}