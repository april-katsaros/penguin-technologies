using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ITDesk.DatabaseClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

[assembly: InternalsVisibleTo("ITDesk.Tests")]
namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class holds all the events in the database and allows us to manage and edit them easily
/// </summary>
public class EventManager {
    ITDeskContext _context;

    /// <summary>
    /// Sets the database context needed to interact with the database
    /// <param name="conext"> The database context</param>
    /// </summary>
    public EventManager(ITDeskContext context) {
        _context = context;
        UpdateEventStatuses();
    }

    /// <summary>
    /// Checks if the user has any outstanding events in the list, if there exists one the client will not be allowed to add it, otherwise we will add the event to the list
    /// Needs to be async to accomodate for Remote events
    /// <param name="client"> The currently loggedin user</param>
    /// <param name="newevent"> The new event to be added to the list</param>
    /// <exception cref="Exception">In case an event can not be added for any of many reasons, this exception is thrown</exception>
    /// </summary>
    public async Task<string> AddEvent(User client, Event newevent)
    {
        if (client.GetType() != typeof(Client)) throw new Exception("You must be a client to add an event");
        if (!client.Id.Equals(newevent.ClientId)) throw new Exception("You are not the same client as the event");
        bool eventExists = _context.Events.FirstOrDefault(e => e.Id == newevent.Id) != null;
        if (eventExists) throw new Exception("You cannot add an event when the event has already been added");
        if (HasOutstandingEvents(client)) throw new Exception("You cannot add an event when the client has outstanding events");
        _context.Events.Add(newevent);
        if (newevent.GetType() == typeof(RemoteEvent))
        {
            RemoteEvent remoteEvent = (RemoteEvent)newevent;
            MapsApi.RouteResult r = await RemoteEvent.GetARoute.GetRoute(remoteEvent.Location, remoteEvent.Id);
            Console.WriteLine(r);
            _context.RouteResults.Add(r);
            await _context.SaveChangesAsync();
            return "";
        }
        _context.SaveChanges();
        return "";
    }

    /// <summary>
    /// Assigns the current logged in employee to the given event as long as it does not conflict with any of their other events, fits in their schedule and the needed resources are available for the requested time
    /// <param name="employee"> The currently logged in employee</param>
    /// <param name="eventid"> The event the employee wishes to be assigned to</param>
    /// <param name="resources"> The selected resources the employee will need</param>
    /// <param name="date"> The date the employee will do the event</param>
    /// </summary>
    public void MarkEventAsActive(User employee, string eventid, List<string> resourceIds, WorkTime date)
    {
        if (date.StartTime < DateTimeOffset.Now)
            throw new Exception("The date is in the past");
        Event? e = _context.Events.FirstOrDefault(e => e.Id == eventid);
        if (e is null)
            throw new Exception($"Event with id {eventid} was not found");
        if (e.EmployeeId is not null)
            throw new Exception("This event already has an employee.");
        if (employee.GetType() != typeof(Employee))
            throw new Exception("You must be an employee to mark an event as active");
        Employee emp = (Employee)employee;
        EmployeeChecks(e, emp, date);
        HashSet<string> ids = new HashSet<string>(resourceIds);
        List<Resource> resources = _context.Resources.Where(r => ids.Contains(r.Id)).ToList();
        
        ResourceHandling(e, date, resources);
        e.EmployeeId = employee.Id;
        e.Resources = resources;
        if (resourceIds.Count > 0)
            e.ResourceIds = resourceIds;
        _context.WorkTime.Add(date);
        _context.SaveChanges();
        e.WorkTimeId = date.Id;
        e.Status = Status.InProgress;
        e.Task.Hours = e.Date.EndTime.Subtract(e.Date.StartTime).TotalHours;
        _context.SaveChanges();
    }

    /// <summary>
    /// Checks if the employee can be assigned to the event given a worktime
    /// </summary>
    /// <param name="e">The event</param>
    /// <param name="emp">The employee</param>
    /// <param name="date">The date of the event</param>
    /// <exception cref="Exception">Thrown when the employee can not be assigned</exception>
    private void EmployeeChecks(Event e, Employee emp, WorkTime date)
    {
        emp.WorkingHours = _context.WorkTime.Where(w => w.Employees.Contains(emp)).ToList();
        if (HasEventsAtSameTime(emp, date))
            throw new Exception($"{emp.Username} has an event at the same time");
        if (!FitsInSchedule(emp, date))
            throw new Exception($"The given time does not fit in the schedule of {emp.Username}, {date}");
        List<Task> empSpecialties = _context.Tasks.Where(t => t.Employees.Any(e => e.Id == emp.Id)).ToList();
        foreach (Task task in empSpecialties)
            if (task.GetType() == e.Task.GetType())
                return;
        throw new Exception("This task is not under your jurisdiction");
    }

    /// <summary>
    /// Validates the resources in a list and adds the event to the resources
    /// </summary>
    /// <param name="e">The event</param>
    /// <param name="date">The date that will be used to validate</param>
    /// <param name="resources">The resources to be validated and added</param>
    private void ResourceHandling(Event e, WorkTime date, List<Resource> resources)
    {
        foreach (Resource @resource in resources)
            ResourceValidation(e, date, @resource);
        foreach (Resource @resource in resources)
            ResourceAdding(e, date, @resource);
    }

    /// <summary>
    /// Validates that a resource could be safely used for an event
    /// </summary>
    /// <param name="e">The event</param>
    /// <param name="date">The date that the event will take place</param>
    /// <param name="resource">The resource being validated</param>
    /// <exception cref="Exception">Thrown when the resource can not be used</exception>
    private void ResourceValidation(Event e, WorkTime date, Resource resource)
    {
        if (!resource.CheckAvailability(date))
            throw new Exception(resource.Name + " does not fit in the schedule");
        if (resource is CleaningResource)
        {
            CleaningResource cr = (CleaningResource)resource;
            foreach (var info in cr.Products)
            {
                if (info.RemainingAmount - 1 < 0)
                    throw new Exception(
                        $"The resource {resource.Name} does not contain enough {Regex.Replace(info.Product.ToString(), "(?<!^)([A-Z])", " $1")}");
            }
        }
        else if (resource is CarResource)
        {
            CarResource cr = (CarResource)resource;
            if (e is not RemoteEvent)
                throw new Exception(resource.Name + " is not needed for a non-remote event");
            RemoteEvent re = (RemoteEvent)e;
            double totalDistance = (double)re.RouteResult.Distance * 2 / 1000;
            double neededGas = cr.GasConsumption * totalDistance;
            if (neededGas > cr.AvailableGas)
                throw new Exception($"The resource {resource.Name} does not have enough gas");
        }
    }

    /// <summary>
    /// Adds the event to the resource
    /// </summary>
    /// <param name="e">The event that will be associated with the resource</param>
    /// <param name="date">The date that the event will take place</param>
    /// <param name="resource">The resource that will be updated</param>
    private void ResourceAdding(Event e, WorkTime date, Resource resource)
    {
        resource.WorkTimes.Add(date);
        resource.Events.Add(e);
        if (resource is CleaningResource)
        {
            CleaningResource cr = (CleaningResource)resource;
            foreach (var info in cr.Products)
            {
                info.RemainingAmount -= 1;
            }
        }
    }

    /// <summary>
    /// Adds all the events in the list to a string in a readable way
    /// <returns> 
    /// A string representing all the evnets
    /// </returns>
    /// </summary>
    public override string ToString()
    {
        List<Event> events = _context.Events.ToList();
        string eventsList = "";
        foreach (Event @event in events)
        {
            eventsList += @event + "\n";
        }
        return eventsList;
    }

    /// <summary>
    /// Will gather all the events that a specific employee manages
    /// <param name="userId"> The user id of the user we wish to check</param>
    /// <returns>
    /// The list representing all the events the employee is assigned to
    /// </returns>
    /// </summary>
    public List<Event> ViewUserEvents(string userId) => _context.Events.Where(e => e.EmployeeId == userId || e.ClientId == userId).ToList();

    /// <summary>
    /// Will make the currently logged in employee the new assignee as long as the previous employee forfeited the event
    /// <param name="employee"> The currently logged in employee</param>
    /// <param name="eventId"> The id of the event you wish to change the employee of</param>
    /// </summary>
    public void ChangeEventAsignee(User employee, string eventId)
    {
        if (employee.GetType() == typeof(Client)) throw new Exception("User must be an employee to edit the assignee of an event");
        Event? @event = _context.Events.FirstOrDefault(e => e.Id == eventId);
        if (@event == null) throw new Exception("Can not find event with id: " + eventId);
        if (@event.Date is not null)
        {
            if(@event.EmployeeId != null) throw new Exception("An employee is already assigned to this event");
            @event.EmployeeId = employee.Id;
            _context.SaveChanges();
            return;
        }
        throw new Exception("Event had no previous assignee. Mark the event as active instead.");
    }

    /// <summary>
    ///  This method will remove the employee of an event only if the logged in user is the same employee
    /// <param name="employeeAdmin">The currently logged in employee</param>
    /// <param name="eventId">The id of the event you wish to change the employee of</param>
    /// </summary>
    public void RemoveCurrentEmployeeFromEvent(User employeeAdmin, string eventId)
    {
        if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("User must be an employee or admin to delete the assignee of an event");
        Event? @event = _context.Events.FirstOrDefault(e => e.Id == eventId);
        if (@event == null) throw new Exception("Can not find event with id: " + eventId);
        if (@event.EmployeeId is null) return;
        if (employeeAdmin.GetType() == typeof(Admin) || @event.EmployeeId == employeeAdmin.Id)
        {
            @event.EmployeeId = null;
            _context.SaveChanges();
            return;
        }
        throw new Exception($"You are not the designated employee of this event {employeeAdmin.Id}.");
    }

    /// <summary>
    /// Will display all events requiring a specific type of resource, only works for employees
    /// <param name="employeeAdmin">The currently logged in user</param>
    /// <param name="resourcetype"> The type of resource you want to view</param>
    /// </summary>
    public List<Event> ViewResourceEvents(User employeeAdmin, string resourcetype)
    {
        if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("To view all events using a specific resource you must be an employee or admin.");
        List<Event> events = _context.Events.ToList();
        events = events.Where(r => r.Resources is not null &&
            r.Resources.Any(r => Regex.Replace(r.GetType().Name, "(?<!^)([A-Z])", " $1") == resourcetype)).ToList();
        return events;
    }

    /// <summary>
    /// Will display all events that are on a specific date
    /// <param name="employeeAdmin">The currently loggedin user</param>
    /// <param name="date"> The date dd/MM/yyyy</param>
    /// <returns>
    /// A list of events filtered to match the date
    /// </returns>
    /// </summary>
    public List<Event> ViewEventsInDateRange(User employeeAdmin, WorkTime date)
    {
        if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("To view all events at a specific time you must be an employee or admin.");
        List<Event> events = _context.Events.ToList();
        List<Event> eventsInRange = new();
        foreach(Event e in events) {
            if(e.Date == null) continue;
            if(e.Date.StartTime >= date.StartTime && e.Date.EndTime <= date.EndTime) eventsInRange.Add(e);
        }
        return eventsInRange;
    }

    /// <summary>
    /// Retrieves a specific event given the id
    /// Should only work for admins and employees
    /// </summary>
    /// <param name="user">The currently loggedin user</param>
    /// <param name="eventId">The id of the event</param>
    /// <returns>The corresponding event</returns>
    /// <exception cref="Exception">If you are a client or the event can not be found, this exception is thrown</exception>
    public Event GetSpecificEvent(User user, string eventId)
    {
        Event? e = _context.Events.FirstOrDefault(e => e.Id == eventId);
        if (user.GetType() == typeof(Client) && e.ClientId != user.Id)
            throw new Exception("You are not the same client as this event so you may not view it");
        if (e != null) return e;
        throw new Exception("No event with id " + eventId + " was found");
    }

    /// <summary>
    /// This method will check if there are any outstanding events a client may have
    /// </summary>
    /// <param name="client">The client we wish to check</param>
    /// <returns>True if they have an outstanding event, false otherwise</returns>
    private bool HasOutstandingEvents(User client)
    {
        List<Event> events = _context.Events.Where(e => e.ClientId == client.Id).ToList();
        if (!events.Any()) return false;
        foreach (Event @event in events)
        {
            if (IsEventToDoOrInProgress(@event)) return true;
        }
        return false;
    }

    /// <summary>
    /// This method is to determine if the status of a given event is to do or completed
    /// </summary>
    /// <param name="event">The event we wish to check</param>
    /// <returns>True if the status is to do or completed false otherwise</returns>
    private bool IsEventToDoOrInProgress(Event @event)
    {
        if (@event.Status == Status.InProgress || @event.Status == Status.ToDo) return true;
        return false;
    }

    /// <summary>
    /// Will set all events to be overdue if more than 24hrs have passed since the due end time
    /// </summary>
    internal void UpdateEventStatuses()
    {
        List<Event> events = _context.Events.ToList();
        foreach (Event @event in events)
        {
            if (@event.Date is null) continue;
            DateTimeOffset checkDate = @event.Date.EndTime.AddDays(1);
            if (checkDate <= DateTimeOffset.UtcNow && IsEventToDoOrInProgress(@event))
            {
                @event.Status = Status.Overdue;
            }
        }
        _context.SaveChanges();
    }

    /// <summary>
    /// Checks if a given WorkTime fits in the schedule of an employee
    /// </summary>
    /// <param name="employee">The employee we wish to check</param>
    /// <param name="date">The WorkTime we want see fits in the employee schedule</param>
    /// <returns>True if the date fits in the schedule, false otherwise</returns>
    private bool FitsInSchedule(Employee employee, WorkTime date)
    {
        foreach (WorkTime wt in employee.WorkingHours)
        {
            bool fitsInBracket = date.StartTime >= wt.StartTime && date.EndTime <= wt.EndTime;
            if (fitsInBracket) return true;
        } 
        return false;
    }

    /// <summary>
    /// Checks if an employee has events they are already assigned to that conflict with a worktime
    /// </summary>
    /// <param name="employee">The employee in question</param>
    /// <param name="date">The date to compare with</param>
    /// <returns>True if there exists events at the same time, false otherwise</returns>
    private bool HasEventsAtSameTime(Employee employee, WorkTime date)
    {
        List<Event> events = _context.Events.Where(e => e.EmployeeId == employee.Id).ToList();
        foreach (Event @event in events)
        {
            bool isOverlapping = @event.Date is not null && @event.Date.StartTime < date.EndTime && date.StartTime < @event.Date.EndTime;
            if (isOverlapping && IsEventToDoOrInProgress(@event))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Will mark an event as completed as long as the requirements are met
    /// </summary>
    /// <param name="employeeAdmin">The currently loggedin user</param>
    /// <param name="eventId">The id of the event you wish to edit</param>
    /// <exception cref="Exception">In case you are not the same employee or the requirements are not met, this exception is thrown</exception>
    public void MarkEventAsCompleted(User employeeAdmin, string eventId)
    {
        Event? e = _context.Events.FirstOrDefault(e => e.Id == eventId);
        if (e is null) throw new Exception("No event with id " + eventId + " was found");
        bool sameEmployee = e.EmployeeId == employeeAdmin.Id;
        bool isInProgress = e.Status == Status.InProgress;
        bool hasEventPassed = e.Date.EndTime < DateTimeOffset.UtcNow;
        if ((sameEmployee && isInProgress && hasEventPassed) || employeeAdmin is Admin)
        {
            e.Status = Status.Completed;
            _context.SaveChanges();
            return;
        }
        throw new Exception("You must be the same employee as the event, an admin to change its status, or the event must be in progress.");
    }

    /// <summary>
    /// Will mark an event as cancelled by the client
    /// </summary>
    /// <param name="client">The currently logged in client</param>
    /// <param name="eventId">The event to modify</param>
    /// <exception cref="Exception">In case the event could not be found</exception>
    /// <exception cref="Exception">In case you are not the same client</exception>
    public void MarkEventAsCancelled(User client, string eventId)
    {
        Event? e = _context.Events.FirstOrDefault(e => e.Id == eventId);
        if (e is null) throw new Exception("No event with id " + eventId + " was found");
        bool sameClient = client.Id == e.ClientId;
        if (sameClient || client is Admin)
        {
            e.Status = Status.Cancelled;
            _context.SaveChanges();
            return;
        }
        throw new Exception("You are not the same client as this event.");
    }
}