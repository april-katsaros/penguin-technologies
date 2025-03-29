namespace ITDesk;

public interface IDataManager
{
    public List<User> LoadUsers();
    public List<Resource> LoadResources();
    public List<Event> LoadEvents();

}