namespace ITDesk;
using System.IO;

/// <summary>
/// Author: Khymari Sandy and Tin Tran
/// This class is what we will use if we wish to load data from a file
/// </summary>
public class FileLoader : IDataManager
{
    string _userLocation = "./assets/data/users.txt";
    string _resouceLocation = "./assets/data/resource.txt";
    string _eventLocation = "./assets/data/events.txt";
    string _productLocation = "./assets/data/products.txt";
    
    /// <summary>
    /// Author: Khymari Sandy
    /// This method will use the users file and format each line into a User object with the correct late binding type depending
    /// on whether the user is an Admin, Employee, or Client
    /// </summary>
    /// <returns>A list of all users</returns>
    /// <exception cref="InvalidDataException">In the case that the Type of user is not correct the exception will be thrown</exception>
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
                    throw new InvalidDataException($"Unknown user type: {seperatedUserData[0]}");
            }
        }
        return users;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This method is what will be used to load all the resources with the correct late binding type from the
    /// resource file
    /// </summary>
    /// <returns>A list of all Resources</returns>
    /// <exception cref="InvalidDataException">In the case that the type of resource given is invalid this exception will be thrown</exception>
    public List<Resource> LoadResources()
    {
        string[] rawResourceData = File.ReadAllLines(_resouceLocation);
        List<Resource> resources = new List<Resource>();
        foreach (string data in rawResourceData)
        {
            string[] seperatedResourceData = data.Split('~');
            Resource current;
            switch (seperatedResourceData[0])
            {
                case "Ca":
                    current = GenerateCar(seperatedResourceData);
                    break;
                case "Cl":
                    current = GenerateCleaning(seperatedResourceData);
                    break;
                case "To":
                    current = GenerateToolKit(seperatedResourceData);
                    break;
                default:
                    throw new InvalidDataException($"Unknown resource type: {seperatedResourceData[0]}");
            }
        }
        return resources;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This method is what will be used to load all events from the event file by reading a singular event as a line in the file
    /// </summary>
    /// <returns>A list of all Events</returns>
    /// <exception cref="InvalidDataException">In the case that the locality of the event is not true or false in the file this exception will be thrown</exception>
    public List<Event> LoadEvents()
    {
        string[] rawEventData = File.ReadAllLines(_eventLocation);
        List<User> users = LoadUsers();
        List<Event> events = new List<Event>();
        foreach (string data in rawEventData)
        {
            string[] seperatedEventData = data.Split('~');
            Event current;
            string id = seperatedEventData[0];
            User client = RetrieveClientForEvent(users, seperatedEventData[1]);
            Task task = GenerateTask(seperatedEventData[3]);
            string description = seperatedEventData[4];
            if (seperatedEventData[2].Equals("true"))
                current = new Event(id, client, task, description);
            else if (seperatedEventData[2].Equals("false"))
                current = new Event(id, client, task, description, seperatedEventData[5]);
            else
                throw new InvalidDataException($"Locality must be true/false not {seperatedEventData[2]}");
            
            events.Add(current);
        }
        return events;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This method is a helper method used in LoadEvents to make a task with the given information
    /// </summary>
    /// <param name="data">The information that will be used to create the task</param>
    /// <returns>A task with the information given in data</returns>
    /// <exception cref="InvalidDataException">In the case that the type of task is invalid this error will be thrown</exception>
    private Task GenerateTask(string data)
    {
        string[] seperatedTaskData = data.Split(',');
        switch (seperatedTaskData[0])
        {
            case "I":
                return new InstallationTask();
            case "S":
                return new SetupTask();
            case "R":
                return new RepairTask();
            case "M":
                return GenerateMaintenanceTask(seperatedTaskData[1]);
        }
        throw new InvalidDataException($"Unknown task type: {seperatedTaskData[0]}");
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that will create 
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    /// <exception cref="InvalidDataException"></exception>
    private MaintenanceTask GenerateMaintenanceTask(string data)
    {
        switch (data)
        {
            case "ApplyThermalPaste":
                return new MaintenanceTask(MaintainType.ApplyThermalPaste);
            case "DeepClean":
                return new MaintenanceTask(MaintainType.DeepClean);
        }
        throw new InvalidDataException($"Unknown maintenance type: {data}");
    }

    private User RetrieveClientForEvent(List<User> users, string clientusername)
    {
        User client = users.Find(x => x.Username == clientusername);
        if (client == null)
            throw new InvalidDataException($"User {clientusername} not found");
        return client;
    }

    private Resource GenerateToolKit(string[] data)
    {
        string id = data[1];
        string name = data[2];
        List<WorkTime> workTimes = GenerateWorkTimes(data[3]);
        List<Tool> tools = GenerateTools(data[4]);
        return new ToolKitResource(id, name, workTimes, tools);
    }

    private List<Tool> GenerateTools(string data)
    {
        List<Tool> tools = new List<Tool>();
        string[] toolData = data.Split(",");
        foreach (string tool in toolData)
        {
            Tool current;
            if (DoesToolAlreadyExist(tool, tools))
                continue;
            switch (tool)
            {
                case "PhillipsHeadScrewDriver":
                    current = Tool.PhillipsHeadScrewDriver;
                    break;
                case "ZipTies":
                    current = Tool.ZipTies;
                    break;
                case "Hammer":
                    current = Tool.Hammer;
                    break;
                case "PowerDrill":
                    current = Tool.PowerDrill;
                    break;
                default:
                    throw new InvalidDataException($"Unknown tool type: {tool}");
            }
            tools.Add(current);
        }
        return tools;
    }

    private Resource GenerateCleaning(string[] data)
    {
        string[] rawProductData = File.ReadAllLines(_productLocation);
        string id = data[1];
        string name = data[2];
        List<WorkTime> workTimes = GenerateWorkTimes(data[3]);
        List<ProductInfo> productInfos = GenerateProductInfos(id, rawProductData);
        return new CleaningResource(id, name, workTimes, productInfos);
    }

    private List<ProductInfo> GenerateProductInfos(string id, string[] data)
    {
        List<ProductInfo> productInfos = new List<ProductInfo>();
        foreach (string line in data)
        {
            string[] seperatedProductData = line.Split('~');
            if (!id.Equals(seperatedProductData[0]))
                continue;
            if (DoesProductAlreadyExist(seperatedProductData[1], productInfos))
                continue;
            Product product;
            switch (seperatedProductData[1])
            {
                case "CompressedAir":
                    product = Product.CompressedAir;
                    break;
                case "ThermalPaste":
                    product = Product.ThermalPaste;
                    break;
                case "MicroFiberCloth":
                    product = Product.MicroFiberCloth;
                    break;
                case "IsopropylAlcohol":
                    product = Product.IsopropylAlcohol;
                    break;
                default:
                    throw new InvalidDataException($"Product type {seperatedProductData[1]} is not valid");
            }

            try
            {
                int remainingAmount = int.Parse(seperatedProductData[2]);
                productInfos.Add(new ProductInfo(product, remainingAmount));
            } catch (FormatException e)
            {
                Console.WriteLine("Could not parse the remaining amount as an int, skipping...");
            }
        }
        return productInfos;
    }

    private bool DoesToolAlreadyExist(string tool, List<Tool> tools)
    {
        if (tools.Count() == 0)
            return false;
        foreach (Tool to in tools)
        {
            if (to.ToString() == tool)
                return true;
        }
        return false;
    }

    private bool DoesProductAlreadyExist(string productString, List<ProductInfo> productInfos)
    {
        if (productInfos.Count() == 0)
            return false;
        foreach (ProductInfo product in productInfos)
        {
            if (product.Product.ToString() == productString)
                return true;
        }
        return false;
    }

    private Resource GenerateCar(string[] seperatedResourceData)
    {
        string id = seperatedResourceData[1];
        string name = seperatedResourceData[2];
        List<WorkTime> workTimes = GenerateWorkTimes(seperatedResourceData[3]); 
        double availableGas = double.Parse(seperatedResourceData[4]);
        return new CarResource(id, name, workTimes, availableGas); //Error will be fixed when constructor in CarResource gets updated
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
        throw new InvalidDataException($"Unknown user type: {type}");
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
            if (DoesSpecialtyAlreadyExists(tasks, id))
                continue;
            Task current;
            switch (id[0])
            {
                case 'I':
                    current = new InstallationTask();
                    tasks.Add(current);
                    break;
                case 'R':
                    current = new RepairTask();
                    tasks.Add(current);
                    break;
                case 'S':
                    current = new SetupTask();
                    tasks.Add(current);
                    break;
                case 'M':
                    tasks.AddRange(GenerateMaintenanceTasks(id));
                    // Change to use M followed by , defining the type of maintenances the employee can do
                    //A new method that makes a list and use tasks.AddRange()
                    break;
                default:
                    throw new InvalidDataException($"Unknown speciality type: {id}");
            }
            
        }
        return tasks;
    }
    
    

    private List<Task> GenerateMaintenanceTasks(string identifiers)
    {
        List<Task> tasks = new List<Task>();
        string[] seperatedIds = identifiers.Split('-');
        for (int i = 1; i < seperatedIds.Length; i++)
        {
            Task current;
            if (DoesMaintenanceTaskAlreadyExists(seperatedIds[i], tasks))
                continue;
            switch (seperatedIds[i])
            {
                case "ApplyThermalPaste":
                    current = new MaintenanceTask(MaintainType.ApplyThermalPaste);
                    break;
                case "DeepClean":
                    current = new MaintenanceTask(MaintainType.DeepClean);
                    break;
                default:
                    throw new InvalidDataException($"Unknown maintain type: {seperatedIds[i]}");
            }
            tasks.Add(current);
        }
        return tasks;
    }

    private bool DoesMaintenanceTaskAlreadyExists(string typename, List<Task> tasks)
    {
        if (tasks.Count() == 0)
            return false;
        foreach (MaintenanceTask @task in tasks)
        {
            if(@task.MaintainType.ToString().Equals(typename))
                return true;
        }
        return false;
    }
    
    private bool DoesSpecialtyAlreadyExists(List<Task> tasks, string id)
    {
        if (tasks.Count == 0)
            return false;
        foreach (Task @task in tasks)
        {
            if (@task.Name[0].Equals(Convert.ToChar(id)))
                return true;
        }
        return false;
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