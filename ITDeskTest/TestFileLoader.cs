using ITDesk;
using ITDesk.DataLoadingClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Newtonsoft.Json;
namespace ITDeskTest;

/// <summary>
/// A file loader that only loads the json files from the test directory.
/// </summary>
public class TestFileLoader : FileLoader {
    static readonly new string PARENT_FILENAME = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.Parent.FullName;
    internal static readonly string UsersLocation = $"{PARENT_FILENAME}/assets/data/testing/users.json";
    internal static readonly string EventLocation = $"{PARENT_FILENAME}/assets/data/testing/events.json";
    internal static readonly string ResourcesLocation = $"{PARENT_FILENAME}/assets/data/testing/resources.json";
    internal static readonly string PasswordsLocation = $"{PARENT_FILENAME}/assets/data/testing/passwords.json";
        
    /// <summary>
    /// Author: Khymari Sandy
    /// Loads the users from a json file and deserializes them into a list of users
    /// </summary>
    /// <returns>The list of deserialized users</returns>
    public override List<User> LoadUsers()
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
    public override List<Resource> LoadResources()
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
    public override List<Event> LoadEvents()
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
    public override List<Password> LoadPasswords()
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
    public override void ExportUsers(List<User> users)
    {
        string json = JsonConvert.SerializeObject(users, Formatting.Indented, new JsonUserConverter());
        File.WriteAllText(UsersLocation, json);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Takes in a list of resources and serializes them into a json file
    /// </summary>
    /// <param name="resources">The list of resources</param>
    public override void ExportResources(List<Resource> resources)
    {
        string json = JsonConvert.SerializeObject(resources, Formatting.Indented, new JsonResourceConverter());
        File.WriteAllText(ResourcesLocation, json);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Takes in a list of events and serializes them into a json file
    /// </summary>
    /// <param name="events">The list of events</param>
    public override void ExportEvents(List<Event> events)
    {
        string json = JsonConvert.SerializeObject(events, Formatting.Indented, new JsonEventConverter());
        File.WriteAllText(EventLocation, json);
    }

    
    /// <summary>
    /// Author: Tin Tran
    /// Takes in a list of passwords and serializes them into a json file
    /// </summary>
    /// <param name="passwords">The list of passwords</param>
    public override void ExportPasswords(List<Password> passwords)
    {
        string json = JsonConvert.SerializeObject(passwords, Formatting.Indented, new JsonPasswordConverter());
        File.WriteAllText(PasswordsLocation, json);
    }

}
