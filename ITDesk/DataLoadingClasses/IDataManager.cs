using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDesk.DataLoadingClasses;

/// <summary>
/// Author: Khymari Sandy and Tin Tran
/// Interface that determines the methods that the data manager must implement
/// </summary>
public interface IDataManager
{
    /// <summary>
    /// Author: Khymari Sandy
    /// Loads the users from a json file
    /// </summary>
    /// <returns>List of deserialized users</returns>
    public List<User> LoadUsers();

    /// <summary>
    /// Author: Khymari Sandy
    /// Loads the resources from a json file
    /// </summary>
    /// <returns>List of deserialized resources</returns>
    public List<Resource> LoadResources();

    /// <summary>
    /// Author: Khymari Sandy
    /// Loads the events from a json file
    /// </summary>
    /// <returns>List of deserialized events</returns>
    public List<Event> LoadEvents();

    /// <summary>
    /// Author: Tin Tran
    /// Loads the passwords from a json file
    /// </summary>
    /// <returns>List of passwords</returns>
    public List<Password> LoadPasswords();

    /// <summary>
    /// Author: Tin Tran
    /// Exports user data to a json file
    /// </summary>
    /// <param name="users">List of users that will be exported</param>
    public void ExportUsers(List<User> users);

    /// <summary>
    /// Author: Tin Tran
    /// Exports resource data to a json file
    /// </summary>
    /// <param name="resources">List of resources that will be exported</param>
    public void ExportResources(List<Resource> resources);

    /// <summary>
    /// Author: Tin Tran
    /// Exports event data to a json file
    /// </summary>
    /// <param name="events">List of events that will be exported</param>
    public void ExportEvents(List<Event> events);
    
    /// <summary>
    /// Author: Tin Tran
    /// Exports password data to a json file
    /// <param name="passwords">List of passwords that will be exported</param>
    /// </summary>
    public void ExportPasswords(List<Password> passwords);
}