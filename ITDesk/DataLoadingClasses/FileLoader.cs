using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Newtonsoft.Json;

namespace ITDesk.DataLoadingClasses;

/// <summary>
/// Author: Khymari Sandy and Tin Tran
/// This class is what we will use if we wish to load/export data from/to a file
/// </summary>
public class FileLoader : IDataManager
{
    static readonly string PARENT_FILENAME = Directory.GetParent(Environment.CurrentDirectory).FullName;
    static string UsersLocation = $"{PARENT_FILENAME}/assets/data/users.json";
    static string EventLocation = $"{PARENT_FILENAME}/assets/data/events.json";
    static string ResourcesLocation = $"{PARENT_FILENAME}/assets/data/resources.json";
    static string PasswordsLocation = $"{PARENT_FILENAME}/assets/data/passwords.json";
    
    public FileLoader(){}

    /// <summary>
    /// Author: Khymari Sandy
    /// Loads the users from a json file and deserializes them into a list of users
    /// </summary>
    /// <returns>The list of deserialized users</returns>
    public virtual List<User> LoadUsers()
    {
        List<User>? users =JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(UsersLocation), new JsonUserConverter());
        if (users is null)
            return new List<User>();
        return users;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Loads the resources from a json file and deserializes them into a list of resources
    /// </summary>
    /// <returns>The list of deserialized resources</returns>
    public virtual List<Resource> LoadResources()
    {
        List<Resource>? resources = JsonConvert.DeserializeObject<List<Resource>>(File.ReadAllText(ResourcesLocation), new JsonResourceConverter());
        if (resources is null)
            return new List<Resource>();
        return resources;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Loads the events from a json file and deserializes them into a list of events
    /// </summary>
    /// <returns>The list of deserialized events</returns>
    public virtual List<Event> LoadEvents()
    {
        List<Event>? events = JsonConvert.DeserializeObject<List<Event>>(File.ReadAllText(EventLocation), new JsonEventConverter());
        if (events is null)
            return new List<Event>();
        return events;
    }
    
    /// <summary>
    /// Author: Tin Tran
    /// Loads the passwords from a json file and deserializes them into a list of passwords
    /// </summary>
    /// <returns>The list of deserialized passwords</returns>
    public virtual List<Password> LoadPasswords()
    {
        List<Password>? passwords =JsonConvert.DeserializeObject<List<Password>>(File.ReadAllText(PasswordsLocation), new JsonPasswordConverter());
        if (passwords is null)
            return new List<Password>();
        return passwords;
    }

    /// <summary>
    /// Author: Tin Tran
    /// Takes in a list of users and serializes them into a json file
    /// </summary>
    /// <param name="users">The list of users</param>
    public virtual void ExportUsers(List<User> users)
    {
        string json = JsonConvert.SerializeObject(users, Formatting.Indented, new JsonUserConverter());
        File.WriteAllText(UsersLocation, json);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Takes in a list of resources and serializes them into a json file
    /// </summary>
    /// <param name="resources">The list of resources</param>
    public virtual void ExportResources(List<Resource> resources)
    {
        string json = JsonConvert.SerializeObject(resources, Formatting.Indented, new JsonResourceConverter());
        File.WriteAllText(ResourcesLocation, json);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Takes in a list of events and serializes them into a json file
    /// </summary>
    /// <param name="events">The list of events</param>
    public virtual void ExportEvents(List<Event> events)
    {
        string json = JsonConvert.SerializeObject(events, Formatting.Indented, new JsonEventConverter());
        File.WriteAllText(EventLocation, json);
    }

    
    /// <summary>
    /// Author: Tin Tran
    /// Takes in a list of passwords and serializes them into a json file
    /// </summary>
    /// <param name="passwords">The list of passwords</param>
    public virtual void ExportPasswords(List<Password> passwords)
    {
        string json = JsonConvert.SerializeObject(passwords, Formatting.Indented, new JsonPasswordConverter());
        File.WriteAllText(PasswordsLocation, json);
    }

}