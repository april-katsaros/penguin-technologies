namespace ITDesk;
using System.IO;
using System.Text;
/// <summary>
/// Author: Khymari Sandy and Tin Tran
/// This class is what we will use if we wish to load data from a file
/// </summary>
public class FileLoader : IDataManager
{
    static string _userLocation = "./assets/data/users.txt";
    static string _resouceLocation = "./assets/data/resource.txt";
    static string _eventLocation = "./assets/data/events.txt";
    static string _productLocation = "./assets/data/products.txt";
    static string _reviewLocation = "./assets/data/reviews.txt";
    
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
            User client = RetrieveClient(users, seperatedEventData[1]);
            Task task = GenerateTask(seperatedEventData[3]);
            string description = seperatedEventData[4];
            if (seperatedEventData[2].Equals("true"))
                current = new Event(id, client, task, description);//Fixed after merge
            else if (seperatedEventData[2].Equals("false"))
                current = new Event(id, client, task, description, seperatedEventData[5]);//Fixed after merge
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
        switch (seperatedTaskData[0])//Will be fixed after merge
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
    /// This is a helper method that will create a maintenance task depending on the given value
    /// </summary>
    /// <param name="data">The maintaintype as a string</param>
    /// <returns></returns>
    /// <exception cref="InvalidDataException">In the case that the maintaintype does not exist this error will be thrown</exception>
    private MaintenanceTask GenerateMaintenanceTask(string data)
    {
        switch (data)//Will be fixed after merge
        {
            case "ApplyThermalPaste":
                return new MaintenanceTask(MaintainType.ApplyThermalPaste);
            case "DeepClean":
                return new MaintenanceTask(MaintainType.DeepClean);
        }
        throw new InvalidDataException($"Unknown maintenance type: {data}");
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that is needed to get which client is needed for a given event
    /// </summary>
    /// <param name="users">The list of all users</param>
    /// <param name="clientusername">The username that we wish to correlate to a specific User for the Event</param>
    /// <returns>The user with the same username as the param</returns>
    /// <exception cref="InvalidDataException">In the case that the client could not be found this exception is thrown</exception>
    private User RetrieveClient(List<User> users, string clientusername)
    {
        User client = users.Find(x => x.Username == clientusername);
        if (client == null)
            throw new InvalidDataException($"User {clientusername} not found");
        return client;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method used to create a tool kit with the data provided 
    /// </summary>
    /// <param name="data">The information that will be used for creating the toolkit</param>
    /// <returns>A toolkit resource with all the data filled in</returns>
    private Resource GenerateToolKit(string[] data)
    {
        string id = data[1];
        string name = data[2];
        List<WorkTime> workTimes = GenerateWorkTimes(data[3]);
        List<Tool> tools = GenerateTools(data[4]);//Will be fixed after merge
        return new ToolKitResource(id, name, workTimes, tools);//Will be fixed after Resource gets updated
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that is needed to create all the tools a given toolkit will contain
    /// </summary>
    /// <param name="data">The tools that we will need for a toolkit</param>
    /// <returns>A List of tools</returns>
    /// <exception cref="InvalidDataException">In the case that tool type is not valid this exception will be thrown</exception>
    private List<Tool> GenerateTools(string data) //Error with Tool will be fixed after merge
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

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that is used to create a CleaningResource with the given data
    /// </summary>
    /// <param name="data">The data that will be used to generate a cleaning resource</param>
    /// <returns>A CleaningResource with all the information from the data param</returns>
    private Resource GenerateCleaning(string[] data)
    {
        string[] rawProductData = File.ReadAllLines(_productLocation);
        string id = data[1];
        string name = data[2];
        List<WorkTime> workTimes = GenerateWorkTimes(data[3]);
        List<ProductInfo> productInfos = GenerateProductInfos(id, rawProductData);
        return new CleaningResource(id, name, workTimes, productInfos);//Error will be fixed when Resource is changed
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper class that is used to generate all the ProductInfos that will be needed for an individual CleaningResource
    /// from the information provided by correlating the ids from the individual files together
    /// </summary>
    /// <param name="id">The id of the cleaningresource</param>
    /// <param name="data">The file represented as a string array</param>
    /// <returns>The list of productinfo for a specific cleaningresource</returns>
    /// <exception cref="InvalidDataException">In case the Product type is invalid, this exception will be thrown</exception>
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

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that checks if the tool we wish to add to the list already exists in the list.
    /// This is needed to ensure no duplicate tools are added
    /// </summary>
    /// <param name="tool">The tool we wish to check in the tool list</param>
    /// <param name="tools">The tool list</param>
    /// <returns>True if the tool already exists, false otherwise</returns>
    private bool DoesToolAlreadyExist(string tool, List<Tool> tools) //Error will be fixed when merged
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

    
    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method used to check if the product we wish to add to the list already exists in the list.
    /// This is needed to ensure no duplicate products are added to the list
    /// </summary>
    /// <param name="productString">The product we wish to check in the tool list</param>
    /// <param name="productInfos">The productInfo list</param>
    /// <returns>True if the tool already exists, false otherwise</returns>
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

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that is used to create a new car with the information provided
    /// </summary>
    /// <param name="seperatedResourceData">The line in the file representing the car data</param>
    /// <returns>A new car with the desired data</returns>
    private Resource GenerateCar(string[] seperatedResourceData)
    {
        string id = seperatedResourceData[1];
        string name = seperatedResourceData[2];
        List<WorkTime> workTimes = GenerateWorkTimes(seperatedResourceData[3]); 
        double availableGas = double.Parse(seperatedResourceData[4]);
        return new CarResource(id, name, workTimes, availableGas); //Error will be fixed when constructor in CarResource gets updated
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method used to create an Admin or client with the given information
    /// </summary>
    /// <param name="seperatedUserData">The data for the user as an array</param>
    /// <param name="type">The type of user we wish to create</param>
    /// <returns>A Client type or an Admin type with the given data</returns>
    /// <exception cref="InvalidDataException">In the event that the type provided is invalid, this exception will be thrown</exception>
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
    
    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that will be used to create an employee with the given data
    /// </summary>
    /// <param name="rawUserData">The data we wish to use upon the employee</param>
    /// <returns>An Employee with the given data filled in</returns>
    private Employee GenerateEmployee(string[] rawUserData)
    {
        string username = rawUserData[1];
        string firstname = rawUserData[2];
        string lastname = rawUserData[3];
        string dateofBirth = rawUserData[4]; //Change to dateTime later
        string description = rawUserData[5];
        List<Task> specialties = GenerateSpecialties(rawUserData[6]);
        List<WorkTime> workingHours = GenerateWorkTimes(rawUserData[7]);
        List<Review> reviews = GenerateReviews(username);
        return new Employee(username, firstname, lastname, dateofBirth, description, specialties, workingHours, reviews);
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that creates a list of Review that correlate to the given employee username
    /// </summary>
    /// <param name="username">The employees username</param>
    /// <returns>The list of reviews that a given employee has</returns>
    private List<Review> GenerateReviews(string username)
    {
        List<User> users = LoadUsers();
        string[] reviews = File.ReadAllLines(_reviewLocation);
        List<Review> reviewList = new List<Review>();
        foreach (string line in reviews)
        {
            string[] seperatedReviewData = line.Split('~');
            Review current;
            if (seperatedReviewData[0].Equals(username))
            {
                Client client = (Client)users.Find(x => x.Username == seperatedReviewData[1]);
                if (client == null)
                {
                    Console.WriteLine("Could not find client");
                    continue;
                }
                string description = seperatedReviewData[2];
                double starRating = double.Parse(seperatedReviewData[3]);
                current = new Review(client, description, starRating);
                reviewList.Add(current);
            }
        }
        return reviewList;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that is used to generate all the specialties that an employee may have
    /// </summary>
    /// <param name="identifiers">The character identifiers for each type of task</param>
    /// <returns>A list of tasks representing the specialties of an employee</returns>
    /// <exception cref="InvalidDataException">In case the identifier is invalid, this exception will be thrown</exception>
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
    
    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that is used to generate all the different type of maintenance tasks an employee may be good at
    /// The loop starts at 1 to skip over the 'M' in the array as that is just an identifier for Maintenance task
    /// </summary>
    /// <param name="identifiers">The maintaintypes that the employee can do</param>
    /// <returns>A list of different Maintenance tasks the employee can do</returns>
    /// <exception cref="InvalidDataException">In the event that the identifier is not valid, this exception is thrown</exception>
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

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper class that is needed to ensure we do not accidentally create multiple maintenance tasks that have the same maintainType
    /// </summary>
    /// <param name="typename">The maintaintype represented as a string</param>
    /// <param name="tasks">The current list of maintenance tasks</param>
    /// <returns>True if the maintaintype already exists in a task, false otherwise</returns>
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
    
    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper class that is used to check if the task we wish to add does not already exist in the list
    /// This does not conflict with multiple Maintenance tasks as it is not called between the creation of maintenance tasks
    /// </summary>
    /// <param name="tasks">The developping list of specialties for an employee</param>
    /// <param name="id">The character representation for the type of task</param>
    /// <returns>True if the task already exists, false otherwise</returns>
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

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper class that is needed to create multiple WorkTimes for a variety of different parent objects
    /// </summary>
    /// <param name="times">A string representing the work times to be added</param>
    /// <returns>A list of WorkTime with the desired information</returns>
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

    /// <summary>
    /// Author: Khymari Sandy
    /// This is a helper method that will be used to convert a string date to a DateTime
    /// </summary>
    /// <param name="date">The date as a string. Format (yyyy,mm,dd,hh,mm)</param>
    /// <returns>A DateTime with the desired information</returns>
    private DateTime GenerateDateTime(string date)
    {
        int[] values = Array.ConvertAll(date.Split(','), int.Parse);
        DateTime dateT = new DateTime(values[0], values[1], values[2], values[3], values[4],0);
        return dateT;
    }

    /// <summary>
    /// Author: Tin Tran
    /// Exports the users to the users.txt file in the assets folder
    /// </summary>
    public void ExportUsers(List<User> users) {
        List<string> userStrings = new List<string>();
        foreach(User user in users) {
            List<string> userInfo = new List<string>();
            // Gets the first letter of the type
            string userTypeLetter = user.GetType().ToString()[0].ToString();
            userInfo.Add(userTypeLetter);
            userInfo.Add(user.Username);
            userInfo.Add(user.FirstName);
            userInfo.Add(user.LastName);
            userInfo.Add(user.DateOfBirth);
            userInfo.Add(user.Description);
            if(userTypeLetter != "E") continue;
            List<string> specialtiesInfo = new List<string>();
            List<string> maintainTypeList = new List<string>();
            foreach(Task task in user.Specialties) {
                specialtiesInfo.Add(task.Name[0].ToString());
                if(task is MaintenanceTask) maintainTypeList.Add(task.MaintainType);
            }
            List<string> workTimeList = new List<string>();
            StringBuilder builder = new StringBuilder();
            List<string> workTimes = new List<string>();
            for(int i = 0; i < user.WorkingHours.Length; i++) {
                builder.Clear();
                if(i > 0) builder.Append("[");
                WorkTime workTime = user.WorkingHours[i];
                workTimeList.Clear();
                workTimeList.Add(workTime.StartTime.Year.ToString());
                workTimeList.Add(workTime.StartTime.Month.ToString());
                workTimeList.Add(workTime.StartTime.Day.ToString());
                workTimeList.Add(workTime.StartTime.Hour.ToString());
                workTimeList.Add(workTime.StartTime.Minute.ToString());
                builder.Append(string.Join(",", workTimeList));
                workTimeList.Clear();
                builder.Append("]");
                workTimeList.Add(workTime.EndTime.Year.ToString());
                workTimeList.Add(workTime.EndTime.Month.ToString());
                workTimeList.Add(workTime.EndTime.Day.ToString());
                workTimeList.Add(workTime.EndTime.Hour.ToString());
                workTimeList.Add(workTime.EndTime.Minute.ToString());
                workTimes.Add(builder.ToString());
            }
            string userInfoStr= string.Join("~", userInfo);
            string specialtiesInfoStr = string.Join(",", specialtiesInfo);
            string workTimesStr = string.Join("", workTimes);
            string userString =  userInfoStr + "~" + specialtiesInfoStr + "~" + workTimesStr;
            userStrings.Add(userString);
        }
        // https://learn.microsoft.com/en-us/dotnet/standard/io/how-to-write-text-to-a-file
        using(StreamWriter writeText = new StreamWriter(_userLocation)) {
            foreach(string line in userStrings) {
                writeText.WriteLine(line);
            }
        }
    }

}