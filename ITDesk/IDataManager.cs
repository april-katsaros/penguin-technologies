namespace ITDesk;

public interface IDataManager
{
    public List<User> LoadUsers();
    public List<Resource> LoadResources();
    public List<Event> LoadEvents();
    public void ExportUsers(List<User> users);
    public void ExportResources(List<Resource> resources);
    public void ExportEvents(List<Event> events);
}