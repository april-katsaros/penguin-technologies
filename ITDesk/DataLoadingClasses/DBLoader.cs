using System.Net.NetworkInformation;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
namespace ITDesk.DataLoadingClasses;

/// <summary>
/// Author: Tin Tran
/// This class is what we will use if we wish to load/export data from/to a database
/// </summary>
public class DBLoader : IDataManager {
    public ITDeskContext Context { get; set; } = null!;
    
    /// <summary>
    /// Constructor for the DBLoader class
    /// </summary>
    /// <param name="context">The DBContext that will be managed</param>
    public DBLoader(ITDeskContext context) {
        Context = context;
    }

    /// <summary>
    /// Loads the users from a database and returns them as a list of users
    /// </summary>
    /// <returns>The list of users</returns>
    public virtual List<User> LoadUsers() {
        List<User> users = Context.Users.ToList<User>();
        GetEmployeeFields(users);
        return users;
    }

    /// <summary>
    /// Gets the employee fields for each employee in the list of users
    /// </summary>
    /// <param name="users">The list of users</param>
    private void GetEmployeeFields(List<User> users) {
        users.FindAll(user => user is Employee).ForEach(user => {
            Employee emp = (Employee)user;
            emp.Specialties = Context.Tasks.Where(t => t.Employees.Contains(emp)).ToList<EventClasses.Task>();
            emp.Reviews = Context.Reviews.Where(r => r.EmployeeId == emp.Id).ToList<Review>();
            SetReviews(emp.Reviews);
            emp.WorkingHours = Context.WorkTime.Where(wt => wt.Employees.Contains(emp)).ToList<WorkTime>();
            emp.Events = Context.Events.Where(e => e.EmployeeId == emp.Id).ToList<Event>();
        });}

    /// <summary>
    /// Sets the user fields for each review in the list of reviews
    /// </summary>
    /// <param name="reviews">The list of reviews</param>
    private void SetReviews(List<Review> reviews) {
        foreach (Review review in reviews) {
            review.Employee = (Employee)Context.Users.FirstOrDefault(u => u.Id == review.EmployeeId);
            review.Client = (Client)Context.Users.FirstOrDefault(u => u.Id == review.ClientId);
        }
    }

    /// <summary>
    /// Loads the resources from a database and returns them as a list of resources
    /// </summary>
    /// <returns>The list of resources</returns>
    public virtual List<Resource> LoadResources() {
        List<Resource> resources = Context.Resources.ToList<Resource>();
        foreach (Resource resource in resources) {
            resource.WorkTimes = Context.WorkTime.Where(wt => wt.Resources.Contains(resource)).ToList<WorkTime>();
            resource.Events = Context.Events.Where(e => e.ResourceIds.Contains(resource.Id)).ToList<Event>();
        }
        GetCleaningResourceFields(resources);
        return resources;
    }

    /// <summary>
    /// Gets the product info for each product in the list of resources
    /// </summary>
    /// <param name="resources">The list of resources</param>
    private void GetCleaningResourceFields(List<Resource> resources) {
        resources.FindAll(resource => resource is CleaningResource).ForEach(resource => {
            CleaningResource cleaningResource = (CleaningResource)resource;
            cleaningResource.Products = Context.ProductInfos.Where(pi => pi.CleaningResourceId == cleaningResource.Id).ToList<ProductInfo>();
        });
    }

    /// <summary>
    /// Loads the events from a database and returns them as a list of events
    /// </summary>
    /// <returns>The list of events</returns>
    public virtual List<Event> LoadEvents() {
        List<Event> events = Context.Events.ToList<Event>();
        foreach (Event @event in events) {
            @event.Task = Context.Tasks.FirstOrDefault(t => t.Id == @event.TaskId);
            @event.Date = Context.WorkTime.FirstOrDefault(wt => wt.Id == @event.WorkTimeId);
        }
        GetRemoteEventFields(events);
        return events;

    }

    /// <summary>
    /// Gets the fields for the remote events in the list of events
    /// </summary>
    /// <param name="events">The list of events</param>
    private void GetRemoteEventFields(List<Event> events) {
        events.FindAll(@event => @event is RemoteEvent).ForEach(@event => {
            RemoteEvent remoteEvent = (RemoteEvent)@event;
            remoteEvent.RouteResult = Context.RouteResults.FirstOrDefault(rr => rr.RemoteEventId == remoteEvent.Id);
        });
    }
    
    /// <summary>
    /// Loads the passwords from a json file and returns them as a list of passwords
    /// </summary>
    /// <returns>The list of passwords</returns>
    public virtual List<Password> LoadPasswords() => Context.Passwords.ToList<Password>();

    /// <summary>
    /// Takes in a list of users and adds them to the database
    /// </summary>
    /// <param name="users">The list of users</param>
    public virtual void ExportUsers(List<User> users)
    {
        foreach (User user in users) {
            Context.Users.Add(user);
            if(user is Employee) {
                Employee emp = (Employee)user;
                Context.Reviews.AddRange(emp.Reviews);
            }
        }
    }

    /// <summary>
    /// Takes in a list of resources and adds them to the database
    /// </summary>
    /// <param name="resources">The list of resources</param>
    public virtual void ExportResources(List<Resource> resources) => resources.ForEach(r => Context.Resources.Add(r));

    /// <summary>
    /// Takes in a list of events and adds them to the database
    /// </summary>
    /// <param name="events">The list of events</param>
    public virtual void ExportEvents(List<Event> events) => events.ForEach(e => Context.Events.Add(e));
    
    /// <summary>
    /// Takes in a list of passwords and adds them to the database
    /// </summary>
    /// <param name="passwords">The list of passwords</param>
    public virtual void ExportPasswords(List<Password> passwords) => passwords.ForEach(p => Context.Passwords.Add(p));

    /// <summary>
    /// Saves the changes made to the database
    /// </summary>
    public virtual void SaveChanges() => Context.SaveChanges();

}

