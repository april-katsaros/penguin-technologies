namespace ITDesk;
using Newtonsoft.Json;

/// <summary>
/// Author: Khymari Sandy and Tin Tran
/// This class is what we will use if we wish to load/export data from/to a file
/// </summary>
public class FileLoader : IDataManager
{
    readonly string _usersLocation = "./assets/data/users.json";
    readonly string _eventLocation = "./assets/data/event.json";
    readonly string _resourcesLocation = "./assets/data/resources.json";

    public List<User> LoadUsers() => JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(_usersLocation), new JsonUserConverter());

    public List<Resource> LoadResources() => JsonConvert.DeserializeObject<List<Resource>>(File.ReadAllText(_resourcesLocation), new JsonResourceConverter());

    public List<Event> LoadEvents() => JsonConvert.DeserializeObject<List<Event>>(File.ReadAllText(_eventLocation), new JsonEventConverter());
}