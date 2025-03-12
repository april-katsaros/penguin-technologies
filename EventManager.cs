/// <summary>
/// Author: Khymari Sandy
/// <summary>

namespace ITDesk;

public class EventManager {
    public List<Event> _events;

    /// <summary>
    /// Initializes the _event variable
    public EventManager() {
        this._events = new List<Event>();
    }

    /// <summary>
    /// Checks if the user has any outstanding events in the list, if there exists one the client will not be allowed to add it, otherwise we will add the event to the list
    /// <param name="client"> The currently logged in user
    /// <param name="newevent"> The new event to be added to the list
    /// </summary>
    public void AddEvent(User client, Event newevent) {}

    /// <summary>
    /// Assignes the current logged in employee to the given event as long as it does not conflict with any of their other events, fits in their schedule and the needed resources are available
    /// <param name="employee"> The currently logged in employee
    /// <param name="eventid"> The event the employee wishes to be assigned to
    /// </summary>
    public void MarkEventAsActive(Employee employee, string eventid) {}

    /// <summary>
    /// Adds all the events in the list to a string in a readable way
    /// <returns> 
    /// A string representing all the evnets
    /// </returns>
    /// </summary>
    public override string ToString() {}

    /// <summary>
    /// Will gather all the events that a specific employee manages
    /// <param name="employee_id"> The id of the employee we wish to check
    /// <returns>
    /// The list representing all the events the employee is assigned to
    /// </returns>
    /// </summary>
    public List<Event> ViewEmployeeEvents(string employee_id) {}

    /// <summary>
    /// Will Simply change the employee the current event is assigned to
    /// <param name="employee"> The currently logged in employee
    /// <param name="event_id"> The id of the event you wish to change the employee of
    /// </summary>
    public void ChangeEventAsignee(User employee, string event_id) {}

    /// <summary>
    /// Helper method to be used in ChangeEventAsignee that simply removes the old asignee beforehand
    /// <param name="event_id">The id of the event you wish to change the employee of
    /// </summary>
    private void RemoveCurrentEmployee(string event_id) {}

    /// <summary>
    /// Will display all events requiring a specific type of resource, only works for employees
    /// <param name="resource"> The type of resource you want to view
    /// </summary>
    public List<Event> ViewResourceEvents(User employee, IResource resource) {}

    /// <summary>
    /// Will display all events that are on a specific date
    /// <param name="date"> The date dd/MM/YYYY
    /// <returns>
    /// A list of events filtered to match the date
    /// </returns>
    /// </summary>
    public List<Event> ViewEventsAtTime(string date) {}
}