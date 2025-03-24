namespace ITDesk;

public interface ILoader
{
    public List<User> LoadUsers();
    public List<Resource> LoadResources();
    public List<Event> LoadEvents();
}