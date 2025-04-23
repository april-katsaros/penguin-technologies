// using System.Runtime.CompilerServices;
// using ITDesk.DataLoadingClasses;
// using ITDesk.ResourceClasses;
// using ITDesk.UserClasses;

// [assembly: InternalsVisibleTo("ITDesk.Tests")]
// namespace ITDesk.EventClasses;

// /// <summary>
// /// Author: Khymari Sandy
// /// This class holds all the events in the database and allows us to manage and edit them easily
// /// </summary>
// public class EventManager {
//     private List<Event> _events;
//     public List<Event> Events => _events;

//     /// <summary>
//     /// Initializes the _event variable to be that of the values from the database or another source
//     /// <param name="loader">The loader that will be used to fill the needed data into _events</param>
//     /// </summary>
//     public EventManager(IDataManager loader) {
//         _events = loader.LoadEvents();
//     }

//     /// <summary>
//     /// Constructor for loading events from an event list
//     /// </summary>
//     /// <param name="events">The list of events</param>
//     public EventManager(List<Event> events)
//     {
//         _events = events;
//     }

//     /// <summary>
//     /// Checks if the user has any outstanding events in the list, if there exists one the client will not be allowed to add it, otherwise we will add the event to the list
//     /// <param name="client"> The currently loggedin user</param>
//     /// <param name="newevent"> The new event to be added to the list</param>
//     /// <exception cref="Exception">In case an event can not be added for any of many reasons, this exception is thrown</exception>
//     /// </summary>
//     public void AddEvent(User client, Event newevent)
//     {
//         if (client.GetType() != typeof(Client)) throw new Exception("You must be a client to add an event");
//         if (HasOutstandingEvents(client)) throw new Exception("You cannot add an event when the client has outstanding events");
//         if (!client.Id.Equals(newevent.ClientId)) throw new Exception("You are not the same client as the event");
//         if (_events.Find(@events => @events.Id == newevent.Id) is not null)
//             throw new Exception("You cannot add an event when the event has already been added");
//         newevent.Client = (Client)client;
//         _events.Add(newevent);
//     }

//     /// <summary>
//     /// Assigns the current logged in employee to the given event as long as it does not conflict with any of their other events, fits in their schedule and the needed resources are available for the requested time
//     /// <param name="employee"> The currently logged in employee</param>
//     /// <param name="eventid"> The event the employee wishes to be assigned to</param>
//     /// <param name="resources"> The selected resources the employee will need</param>
//     /// <param name="date"> The date the employee will do the event</param>
//     /// </summary>
//     public void MarkEventAsActive(User employee, string eventid, List<Resource> resources, WorkTime date)
//     {
//         if (employee.GetType() != typeof(Employee))
//             throw new Exception("You must be an employee to mark an event as active");
//         if (!FitsInSchedule((Employee)employee, date)) throw new Exception("The given time does not fit in the schedule of the current employee");
//         List<string> resourceIds = new();
//         foreach (Resource @resource in resources)
//         {
//             if (!@resource.CheckAvailability(date))
//                 throw new Exception(@resource.Name + " does not fit in the schedule");
//             resourceIds.Add(@resource.Id);
//         }
//         foreach (Event @event in _events)
//         {
//             if (@event.Id == eventid)
//             {
//                 @event.Employee = (Employee)employee;
//                 @event.EmployeeId = employee.Id;
//                 @event.ResourceIds = resourceIds;
//                 @event.Date = date;
//                 @event.Status = Status.InProgress;
//             }
//         }
//     }

//     /// <summary>
//     /// Adds all the events in the list to a string in a readable way
//     /// <returns> 
//     /// A string representing all the evnets
//     /// </returns>
//     /// </summary>
//     public override string ToString()
//     {
//         string events = "";
//         foreach (Event @event in _events)
//         {
//             events += @event + "\n";
//         }
//         return events;
//     }

//     /// <summary>
//     /// Will gather all the events that a specific employee manages
//     /// <param name="employeeId"> The username of the employee we wish to check</param>
//     /// <returns>
//     /// The list representing all the events the employee is assigned to
//     /// </returns>
//     /// </summary>
//     public List<Event> ViewEmployeeEvents(string employeeId)
//     {
//         List<Event> events = new List<Event>();
//         foreach (Event @event in _events)
//         {
//             if (@event.EmployeeId != null && @event.EmployeeId == employeeId) events.Add(@event);
//         }
//         return events;
//     }

//     /// <summary>
//     /// Will make the currently logged in employee the new assignee as long as the previous employee forfeited the event
//     /// <param name="employee"> The currently logged in employee</param>
//     /// <param name="eventId"> The id of the event you wish to change the employee of</param>
//     /// </summary>
//     public void ChangeEventAsignee(User employee, string eventId)
//     {
//         if (employee.GetType() == typeof(Client)) throw new Exception("User must be an employee to edit the assignee of an event");
//         foreach (Event @event in _events)
//         {
//             if (@event.Id.Equals(eventId))
//             {
//                 if(@event.Employee != null) throw new Exception("An employee is already assigned to this event");
//                 @event.EmployeeId = employee.Id;
//                 @event.Employee = (Employee)employee;
//                 return;
//             }
//         }
//         throw new Exception("Can not find event with id: " + eventId);
//     }

//     /// <summary>
//     ///  This method will remove the employee of an event only if the logged in user is the same employee
//     /// <param name="employeeAdmin">The currently logged in employee</param>
//     /// <param name="eventId">The id of the event you wish to change the employee of</param>
//     /// </summary>
//     public void RemoveCurrentEmployeeFromEvent(User employeeAdmin, string eventId)
//     {
//         if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("User must be an employee or admin to delete the assignee of an event");
//         foreach (Event @event in _events)
//         {
//             if ((@event.EmployeeId == employeeAdmin.Id) && (@event.Id == eventId))
//             {
//                 @event.Employee = null;
//                 @event.EmployeeId = null;
//                 return;
//             }
//         }
//         throw new Exception("Event with id " + eventId + " was not found or you are not the designated employee.");
//     }

//     /// <summary>
//     /// Will display all events requiring a specific type of resource, only works for employees
//     /// <param name="employeeAdmin">The currently logged in user</param>
//     /// <param name="resourceId"> The type id of the resource you want to view</param>
//     /// </summary>
//     public List<Event> ViewResourceEvents(User employeeAdmin, string resourceId)
//     {
//         if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("To view all events using a specific resource you must be an employee or admin.");
//         return _events.Where(e => e.ResourceIds.Contains(resourceId)).ToList();
//     }

//     /// <summary>
//     /// Will display all events that are on a specific date
//     /// <param name="employeeAdmin">The currently loggedin user</param>
//     /// <param name="date"> The date dd/MM/yyyy</param>
//     /// <returns>
//     /// A list of events filtered to match the date
//     /// </returns>
//     /// </summary>
//     public List<Event> ViewEventsInDateRange(User employeeAdmin, WorkTime date)
//     {
//         if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("To view all events at a specific time you must be an employee or admin.");
//         return _events.Where(e => e.Date.StartTime >= date.StartTime && e.Date.EndTime <= date.EndTime).ToList();
//     }

//     /// <summary>
//     /// Retrieves a specific event given the id
//     /// Should only work for admins and employees
//     /// </summary>
//     /// <param name="employeeAdmin">The currently loggedin user</param>
//     /// <param name="eventId">The id of the event</param>
//     /// <returns>The corresponding event</returns>
//     /// <exception cref="Exception">If you are a client or the event can not be found, this exception is thrown</exception>
//     public Event GetSpecificEvent(User employeeAdmin, string eventId)
//     {
//         if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("To view a specific event you must be an admin or employee.");
//         Event? e = _events.Find(e => e.Id == eventId);
//         if (e != null) return e;
//         throw new Exception("No event with id " + eventId + " was found");
//     }

//     /// <summary>
//     /// This method will check if there are any outstanding events a client may have
//     /// </summary>
//     /// <param name="client">The client we wish to check</param>
//     /// <returns>True if they have an outstanding event, false otherwise</returns>
//     private bool HasOutstandingEvents(User client)
//     {
//         foreach (Event @event in _events)
//         {
//             if (@event.ClientId == client.Id && IsEventToDoOrInProgress(@event)) return true;
//         }
//         return false;
//     }

//     /// <summary>
//     /// This method is to determine if the status of a given event is to do or completed
//     /// </summary>
//     /// <param name="event">The event we wish to check</param>
//     /// <returns>True if the status is to do or completed false otherwise</returns>
//     private bool IsEventToDoOrInProgress(Event @event)
//     {
//         if (@event.Status == Status.InProgress || @event.Status == Status.ToDo) return true;
//         return false;
//     }

//     /// <summary>
//     /// Will set all events to be overdue if more than 24hrs have passed since the due end time
//     /// </summary>
//     internal void UpdateEventStatuses()
//     {
//         foreach (Event @event in _events)
//         {
//             if (@event.Date is null) continue;
//             DateTimeOffset checkDate = @event.Date.EndTime.AddDays(1);
//             if (checkDate <= DateTimeOffset.UtcNow)
//                 @event.Status = Status.Overdue;
//         }
//     }

//     /// <summary>
//     /// Checks if a given WorkTime fits in the schedule of an employee
//     /// </summary>
//     /// <param name="employee">The employee we wish to check</param>
//     /// <param name="date">The WorkTime we want see fits in the employee schedule</param>
//     /// <returns>True if the date fits in the schedule, false otherwise</returns>
//     private bool FitsInSchedule(Employee employee, WorkTime date)
//     {
//         foreach (WorkTime wt in employee.WorkingHours)
//         {
//             bool eventAtSameTime = !HasEventsAtSameTime(employee, date);
//             bool fitsInBracket = date.StartTime >= wt.StartTime && date.EndTime <= wt.EndTime;
//             if (fitsInBracket && eventAtSameTime) return true;
//         } 
//         return false;
//     }

//     /// <summary>
//     /// Checks if an employee has events they are already assigned to that conflict with a worktime
//     /// </summary>
//     /// <param name="employee">The employee in question</param>
//     /// <param name="date">The date to compare with</param>
//     /// <returns>True if there exists events at the same time, false otherwise</returns>
//     private bool HasEventsAtSameTime(Employee employee, WorkTime date)
//     {
//         foreach (Event @event in _events)
//         {
//             if (@event.EmployeeId == employee.Id)
//             {
//                 bool isOverlapping = @event.Date.StartTime < date.EndTime && date.StartTime < @event.Date.EndTime;
//                 if (isOverlapping && IsEventToDoOrInProgress(@event))
//                     return true;
//             }
//         }
//         return false;
//     }

//     /// <summary>
//     /// Will mark an event as completed as long as the requirements are met
//     /// </summary>
//     /// <param name="employeeAdmin">The currently loggedin user</param>
//     /// <param name="eventId">The id of the event you wish to edit</param>
//     /// <exception cref="Exception">In case you are not the same employee or the requirements are not met, this exception is thrown</exception>
//     public void MarkEventAsCompleted(User employeeAdmin, string eventId)
//     {
//         if (employeeAdmin.GetType() == typeof(Client)) throw new Exception("User must be an employee to Mark an event");
//         Event? e = _events.Find(e => e.Id == eventId);
//         if (e is null) throw new Exception("No event with id " + eventId + " was found");
//         if ((e.EmployeeId == employeeAdmin.Id && e.Status == Status.InProgress && e.Date.EndTime < DateTimeOffset.UtcNow) || employeeAdmin.GetType() == typeof(Admin))
//         {
//             e.Status = Status.Completed;
//             return;
//         }

//         throw new Exception("You must be the same employee as the event, an admin to change its status, or the event must be in progress.");
//     }

// }