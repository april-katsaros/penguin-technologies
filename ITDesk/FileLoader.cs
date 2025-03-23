namespace ITDesk;
using System.IO;

public class FileLoader : ILoader
{
    string _userLocation = "../assets/data/users.txt";
    string _resouceLocation = "../assets/data/resouce.txt";
    string _eventLocation = "../assets/data/events.txt";
    string _productLocation = "../assets/data/products.txt";
    
    public List<User> LoadUsers()
    {
        string[] rawUserData = File.ReadAllLines(_userLocation);
        foreach (string data in rawUserData)
        {
            string[] seperatedUserData = data.Split('~');
            
        }
    }

    public List<Resource> LoadResources()
    {
        string[] rawResourceData = File.ReadAllLines(_resouceLocation);
        string[] rawProductData = File.ReadAllLines(_productLocation);
    }

    public List<Event> LoadEvents()
    {
        string[] rawEventData = File.ReadAllLines(_eventLocation);
    }
}