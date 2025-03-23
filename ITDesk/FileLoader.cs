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
        List<User> users = new List<User>();
        string[] rawUserData = File.ReadAllLines(_userLocation);
        foreach (string data in rawUserData)
        {
            string[] seperatedUserData = data.Split('~');
            User current;
            switch (seperatedUserData[0])
            {
                case "E":
                    current = GenerateEmployee(seperatedUserData);
                    break;
                case "C":
                    current = GenerateClientAdmin(seperatedUserData, "C");
                    break;
                case "A":
                    current = GenerateClientAdmin(seperatedUserData, "A");
                    break;
                default:
                    throw new Exception($"Unknown user type: {seperatedUserData[0]}");
            }
        }
        return users;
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

    private User GenerateClientAdmin(string[] seperatedUserData, string type)
    {
        string username = seperatedUserData[1];
        string firstName = seperatedUserData[2];
        string lastName = seperatedUserData[3];
        string dateOfBirth = seperatedUserData[4]; //Change to datetime later
        string description = seperatedUserData[5];
        if (type.Equals("C"))
            return new Client(username, firstName, lastName, dateOfBirth, description);
        if (type.Equals("A"))
            return new Admin(username, firstName, lastName, dateOfBirth, description);
        throw new Exception($"Unknown user type: {type}");
    }

    private Employee GenerateEmployee(string[] rawUserData)
    {
        string username = rawUserData[1];
        string firstname = rawUserData[2];
        string lastname = rawUserData[3];
        string dateofBirth = rawUserData[4]; //Change to dateTime later
        string description = rawUserData[5];
        List<Task> specialties = GenerateSpecialties(rawUserData[6]);
        List<WorkTime> workingHours = GenerateWorkTimes(rawUserData[7]);
        return new Employee(username, firstname, lastname, dateofBirth, description, specialties, workingHours);
    }

    private List<Task> GenerateSpecialties(string identifiers)
    {
        List<Task> tasks = new List<Task>();
        string[] seperatedIds = identifiers.Split(',');
        foreach (string id in seperatedIds)
        {
            Task current;
            switch (id)
            {
                case "I":
                    current = new InstallationTask();
                    break;
                case "R":
                    current = new RepairTask();
                    break;
                case "S":
                    current = new SetupTask();
                    break;
                case "M":
                    current = new MaintenanceTask(MaintainType.All); //Make a new type called all which is used for employees
                    break;
                default:
                    throw new Exception($"Unknown speciality type: {id}");
            }
            tasks.Add(current);
        }
        return tasks;
    }

    private List<WorkTime> GenerateWorkTimes(string times)
    {
        List<WorkTime> workTimes = new List<WorkTime>();
        string[] seperatedByDay = times.Split('[');
        foreach (string day in seperatedByDay)
        {
            DateTime startTime = GenerateDateTime(day.Split(']')[0]);
            DateTime endTime = GenerateDateTime(day.Split(']')[1]);
            WorkTime wt = new WorkTime(startTime, endTime);
            workTimes.Add(wt);
        }
        return workTimes;
    }

    private DateTime GenerateDateTime(string date)
    {
        int[] values = Array.ConvertAll(date.Split(','), int.Parse);
        DateTime dateT = new DateTime(values[0], values[1], values[2], values[3], values[4],0);
        return dateT;
    }
}