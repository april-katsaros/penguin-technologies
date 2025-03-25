namespace ITDesk;


/// <summary>
/// Authors: Khymari Sandy and Tin Tran
/// Interface that will be inherited from for the data loaders/exporters
/// </summary>
public interface IDataManager
{
    public List<User> LoadUsers();
    public List<Resource> LoadResources();
    public List<Event> LoadEvents();
    public void ExportUsers(List<User> users);
    public void ExportResources(List<Resource> resources);
    public void ExportEvents(List<Event> events);
}