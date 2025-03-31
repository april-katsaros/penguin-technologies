namespace ITDesk;

/// <summary>
/// Interface that determines the methods that the data manager must implement
/// </summary>
public interface IDataManager
{
    /// <summary>
    /// Loads the users from a json file
    /// </summary>
    /// <returns>List of deserialized users</returns>
    public List<User> LoadUsers();

    /// <summary>
    /// Loads the resources from a json file
    /// </summary>
    /// <returns>List of deserialized resources</returns>
    public List<Resource> LoadResources();

    /// <summary>
    /// Loads the events from a json file
    /// </summary>
    /// <returns>List of deserialized events</returns>
    public List<Event> LoadEvents();

    /// <summary>
    /// Loads the passwords from a json file
    /// </summary>
    /// <returns>List of passwords</returns>
    public List<Password> LoadPasswords();

    /// <summary>
    /// Exports user data to a json file
    /// </summary>
    /// <param name="users">List of users that will be exported</param>
    public void ExportUsers(List<User> users);

    /// <summary>
    /// Exports resource data to a json file
    /// </summary>
    /// <param name="resources">List of resources that will be exported</param>
    public void ExportResources(List<Resource> resources);

    /// <summary>
    /// Exports event data to a json file
    /// </summary>
    /// <param name="events">List of events that will be exported</param>
    public void ExportEvents(List<Event> events);
    
    /// Exports password data to a json file
    /// </summary>
    /// <param name="passwords">List of passwords that will be exported</param>
    public void ExportPasswords(List<Password> passwords);
}