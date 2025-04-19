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
    public virtual List<User> LoadUsers() => Context.Users.ToList<User>();

    /// <summary>
    /// Loads the resources from a database and returns them as a list of resources
    /// </summary>
    /// <returns>The list of resources</returns>
    public virtual List<Resource> LoadResources() => Context.Resources.ToList<Resource>();

    /// <summary>
    /// Loads the events from a database and returns them as a list of events
    /// </summary>
    /// <returns>The list of events</returns>
    public virtual List<Event> LoadEvents() => Context.Events.ToList<Event>();
    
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
        }
    }

    /// <summary>
    /// Takes in a list of resources and adds them to the database
    /// </summary>
    /// <param name="resources">The list of resources</param>
    public virtual void ExportResources(List<Resource> resources)
    {
        foreach (Resource resource in resources) {
            Context.Resources.Add(resource);
        }
    }

    /// <summary>
    /// Takes in a list of events and adds them to the database
    /// </summary>
    /// <param name="events">The list of events</param>
    public virtual void ExportEvents(List<Event> events)
    {
        foreach (Event e in events) {
            Context.Events.Add(e);
        }
    }
    
    /// <summary>
    /// Takes in a list of passwords and adds them to the database
    /// </summary>
    /// <param name="passwords">The list of passwords</param>
    public virtual void ExportPasswords(List<Password> passwords)
    {
        foreach (Password password in passwords) {
            Context.Passwords.Add(password);
        }
    }

}

