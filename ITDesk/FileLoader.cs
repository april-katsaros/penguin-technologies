namespace ITDesk;
using Newtonsoft.Json;

/// <summary>
/// Author: Khymari Sandy and Tin Tran
/// This class is what we will use if we wish to load/export data from/to a file
/// </summary>
public class FileLoader : IDataManager
{
    readonly string _employeeLocation = "./assets/data/employee.json";
    readonly string _clientLocation = "./assets/data/client.json";
    readonly string _adminLocation = "./assets/data/admin.json";
    readonly string _eventLocation = "./assets/data/event.json";
    readonly string _carLocation = "./assets/data/car.json";
    readonly string _cleaningLocation = "./assets/data/cleaning.json";
    readonly string _toolkitLocation = "./assets/data/toolkit.json";

    public List<User> LoadUsers()
    {
        List<User> users = new List<User>();
        
        string adminJson = File.ReadAllText(_adminLocation);
        List<Admin> admins = JsonConvert.DeserializeObject<List<Admin>>(adminJson);
        if (admins != null)
            users.AddRange(admins);
        
        string clientJson = File.ReadAllText(_clientLocation);
        List<Client> clients = JsonConvert.DeserializeObject<List<Client>>(clientJson);
        if (clients != null)
            users.AddRange(clients);
        
        string employeeJson = File.ReadAllText(_employeeLocation);
        List<Employee> employees = JsonConvert.DeserializeObject<List<Employee>>(employeeJson);
        if (employees != null)
            users.AddRange(employees);
        return users;
    }

    public List<Resource> LoadResources()
    {
        
    }

    public List<Event> LoadEvents()
    {
        
    }
}