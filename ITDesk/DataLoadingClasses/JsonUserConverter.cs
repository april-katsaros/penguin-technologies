using ITDesk.EventClasses;
using ITDesk.UserClasses;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Task = ITDesk.EventClasses.Task;

namespace ITDesk.DataLoadingClasses;

/// <summary>
/// Author: Khymari Sandy (import) and Tin Tran (export)
/// This class is used to handle creating objects for the various types of users we have
/// https://www.newtonsoft.com/json/help/html/CustomJsonConverter.htm 
/// </summary>
public class JsonUserConverter : JsonConverter
{
    /// <summary>
    /// Author: Khymari Sandy
    /// Essentially dictates that this can only convert objects that are of the user type
    /// </summary>
    /// <param name="objectType">The type of object that the converter is trying to deserialize</param>
    /// <returns>true if the objectType is a User, false otherwise</returns>
    // https://stackoverflow.com/questions/8699053/how-to-check-if-a-class-inherits-another-class-without-instantiating-it
    public override bool CanConvert(Type objectType) => typeof(User).IsAssignableFrom(objectType);

    /// <summary>
    /// Author: Khymari Sandy
    /// This is used to read the data from a json and return a User object from the data within
    /// </summary>
    /// <param name="reader">Used to access serialized data of JSON</param>
    /// <param name="objectType">The type of the object we are trying to convert it to</param>
    /// <param name="existingValue"></param>
    /// <param name="serializer"></param>
    /// <returns>A user with the proper late binding type</returns>
    /// <exception cref="ArgumentNullException">In the event that there is no value for usertype in the JSON, this error is thrown</exception>
    /// <exception cref="InvalidDataException">In the event that the provided usertype in the JSON does not exist, this error is thrown</exception>
    public override User ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        JObject jObject = JObject.Load(reader);
        JToken? usertype = jObject["usertype"];
        if (usertype == null) throw new ArgumentNullException($"Found no usertype in json");
        string? type = usertype.Value<string>();
        if (type is null) throw new ArgumentNullException($"Found no type in json");
        if (!type.Equals("Employee")) return NotEmployee(jObject, serializer);
        if (type.Equals("Employee")) return IsEmployee(jObject, serializer);
        throw new InvalidDataException($"Found unknown user type {jObject["usertype"]} in json users.json");
    }

    /// <summary>
    /// Author: Tin Tran
    /// Exports the user data in the proper JSON format
    /// </summary>
    /// <param name="writer">Generates JSON data</param>
    /// <param name="value">Object that will be serialized</param>
    /// <param name="serializer">Controls how the object will be serialized</param>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) {
        // https://zetbit.tech/categories/asp-dot-net-core/26/mastering-json-in-c-sharp-with-newtonsoft-json
        User user = (User)value;
        JObject jo = new JObject {
            {"usertype", user.GetType().Name },
            {"_id", user.Id },
            {"Username", user.Username },
            {"FirstName", user.FirstName },
            {"LastName", user.LastName },
            {"Pronouns", user.Pronouns },
            {"_dateOfBirth", user.DateOfBirth },
            {"Description", user.Description },
        };
        if(user is Employee) WriteEmployeeDetails(user, jo);
        jo.WriteTo(writer);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds the employee specific properties to the JSON object
    /// </summary>
    /// <param name="u">The user that the information will be pulled from</param>
    /// <param name="jo">The json object that will be written to the json file</param>
    private void WriteEmployeeDetails(User u, JObject jo) {
        Employee e = (Employee)u;

        List<Dictionary<string, object>> specialties = new List<Dictionary<string, object>>();
        ParseSpecialties(e, specialties);
        jo.Add("@specialties", JToken.FromObject(specialties));

        jo.Add("@workingHours", JToken.FromObject(e.WorkingHours));
        
        List<Dictionary<string, object>> reviews = new List<Dictionary<string, object>>();
        ParseReviews(e, reviews);
        jo.Add("@reviews", JToken.FromObject(reviews));
    }

    /// <summary>
    /// Author: Tin Tran
    /// Parses the specialties of the employee and adds them to the list of specialties
    /// </summary>
    /// <param name="e">Employee where specialties will come from</param>
    /// <param name="specialties">The list of specialties that will be added to the json object</param>
    private void ParseSpecialties(Employee e, List<Dictionary<string, object>> specialties) {
        foreach (Task task in e.Specialties) {
            string taskType = task.GetType().Name;
            string taskName = GetTaskName(taskType);
            Dictionary<string, object> taskDetails = new Dictionary<string, object>();
            taskDetails.Add("type", taskName);
            if(taskType.Equals("MaintenanceTask")) HandleMaintenanceTask(task, taskDetails);
            specialties.Add(taskDetails);
        }
    }

    /// <summary>
    /// Author: Tin Tran
    /// Gets the task name based on the task type
    /// Internal as it will be used in the event converter
    /// </summary>
    /// <param name="taskType">The raw task name</param>
    /// <returns>The cleaned task name</returns>
    /// <exception cref="InvalidDataException">Thrown if the raw task name is not a valid task</exception>
    internal static string GetTaskName(string taskType) {
        return taskType switch {
            "InstallationTask" => "Installation Task",
            "SetupTask" => "Setup Task",
            "RepairTask" => "Repair Task",
            "MaintenanceTask" => "Maintenance Task",
            _ => throw new InvalidDataException($"User type {taskType} is not valid.")
        };
    }
    
    /// <summary>
    /// Author: Tin Tran
    /// If the task is a maintenance task, this method will add the maintain type to the task details
    /// </summary>
    /// <param name="task">The type of maintain task</param>
    /// <param name="taskDetails">The dictionary that the information will be added to</param>
    private void HandleMaintenanceTask(Task task, Dictionary<string, object> taskDetails) {
        MaintenanceTask maintainTask = (MaintenanceTask)task;
        taskDetails.Add("@maintainType", 
        maintainTask.MaintainType == MaintainType.DeepClean ? 1 : 0);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Parses the reviews of the employee and adds them to the list of reviews
    /// </summary>
    /// <param name="e">The employee that has the reviews</param>
    /// <param name="reviews">The list of reviews that will be added to the json object</param>
    private void ParseReviews(Employee e, List<Dictionary<string, object>> reviews) {
        foreach (Review review in e.Reviews) {
            Dictionary<string, object> reviewDetails = new Dictionary<string, object>();
            reviewDetails.Add("Reviewer", review.ReviewerName);
            reviewDetails.Add("Text", review.Text);
            reviewDetails.Add("StarRating", review.StarRating);
            reviews.Add(reviewDetails);
        }
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Used to make Clients and Admins and ensures their late binding is correct
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for a client/admin object</param>
    /// <returns>A client or admin with User early binding</returns>
    /// <exception cref="InvalidDataException">In the event that the usertype is wrong this error is thrown</exception>
    private User NotEmployee(JObject jObject, JsonSerializer serializer)
    {
        string? type = jObject["usertype"]?.Value<string>();
        if (type is null) throw new ArgumentNullException($"Found no usertype in json");
        if (type.Equals("Client"))
        {
            Client? @client = new Client();
            serializer.Populate(jObject.CreateReader(), @client);
            if (client is null) throw new ArgumentNullException($"Could not create the client");
            return client;
        }

        if (type.Equals("Admin"))
        {
            Admin? @admin = new Admin();
            serializer.Populate(jObject.CreateReader(), @admin);
            if (admin is null) throw new ArgumentNullException($"Could not create the admin");
            return admin;
        }
        throw new InvalidDataException($"User type {type} is not valid.");
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Used to make an Employee and ensures their late binding is correct
    /// Creates an employee object and adds the specialties to the employee before returning it
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for an employee object</param>
    /// <returns>An employee with User early binding</returns>
    /// <exception cref="InvalidDataException">In the event that the specialty type is wrong this error is thrown</exception>
    private User IsEmployee(JObject jObject, JsonSerializer serializer)
    {
        Employee? @employee = new Employee();
        serializer.Populate(jObject.CreateReader(), employee);
        if (employee is null) throw new ArgumentNullException($"Could not create the employee");
        JToken? special = jObject["@specialties"];
        if (special is null) throw new ArgumentNullException($"Could not find the specialties");
        JArray specialties = (JArray)special;

        List<Task> tasks = new List<Task>();
        foreach (JToken specialty in specialties)
        {
            string? task = specialty["type"]?.Value<string>();
            Task currentTask = task switch
            {
                "Installation Task" => new InstallationTask(),
                "Setup Task" => new SetupTask(),
                "Repair Task" => new RepairTask(),
                "Maintenance Task" => MakeMaintenanceTask(specialty),
                _ => throw new InvalidDataException($"User type {task} is not valid.")
            };
            tasks.Add(currentTask);
        }
        employee.Specialties = tasks;
        List<WorkTime> workTimes = new List<WorkTime>();
        JToken? wts = jObject["@workingHours"];
        foreach (JToken workTime in wts)
        {
            workTimes.Add(new (workTime["StartTime"].Value<DateTime>(), workTime["EndTime"].Value<DateTime>()));
        }
        employee.WorkingHours = workTimes;
        
        List<Review> reviews = new List<Review>();
        JToken? reviewsToken = jObject["@reviews"];/*
        foreach (JToken review in reviewsToken)
        {
            reviews.Add(new Review(review["Reviewer"].Value<string>(), review["Text"].Value<string>(), review["StarRating"].Value<int>()));
        }
        employee.Reviews = reviews;*/
        employee.WorkingHours = workTimes;
        return employee;
    }

    // Author: Khymari Sandy
    private MaintenanceTask MakeMaintenanceTask(JToken jT)
    {
        int? type = jT["@maintainType"]?.Value<int>();
        if (type is null) throw new ArgumentNullException($"Could not create the maintain type");
        return new MaintenanceTask((MaintainType)(type));
    }
}