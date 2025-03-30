using Newtonsoft.Json;

namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy and Tin Tran
/// This class is what we will use if we wish to load/export data from/to a file
/// </summary>
public class FileLoader : IDataManager
{
    static readonly string PARENT_FILENAME = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.Parent.FullName;
    static readonly string UsersLocation = $"{PARENT_FILENAME}/assets/data/users.json";
    static readonly string EventLocation = $"{PARENT_FILENAME}/assets/data/events.json";
    static readonly string ResourcesLocation = $"{PARENT_FILENAME}/assets/data/resources.json";
    
    public FileLoader(){}

    public List<User> LoadUsers()
    {
        List<User>? users =JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(UsersLocation), new JsonUserConverter());
        if (users is null)
            return new List<User>();
        return users;
    }

    public List<Resource> LoadResources()
    {
        List<Resource>? resources = JsonConvert.DeserializeObject<List<Resource>>(File.ReadAllText(ResourcesLocation), new JsonResourceConverter());
        if (resources is null)
            return new List<Resource>();
        return resources;
    }

    public List<Event> LoadEvents()
    {
        List<Event>? events = JsonConvert.DeserializeObject<List<Event>>(File.ReadAllText(EventLocation), new JsonEventConverter());
        if (events is null)
            return new List<Event>();
        return events;
    }

    
}