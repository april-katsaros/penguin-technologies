using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle creating objects for the various types of users we have
/// https://www.newtonsoft.com/json/help/html/CustomJsonConverter.htm 
/// </summary>
public class JsonUserConverter : JsonConverter
{
    /// <summary>
    /// Essentially dictates that this can only convert objects that are of the user type
    /// </summary>
    /// <param name="objectType">The type of object that the converter is trying to deserialize</param>
    /// <returns>true if the objectType is a User, false otherwise</returns>
    public override bool CanConvert(Type objectType) => objectType == typeof(User);

    /// <summary>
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
    /// Must be implemented to write serialized data to a json file
    /// </summary>
    /// <param name="writer">Generates JSON data</param>
    /// <param name="value">Object that will be serialized</param>
    /// <param name="serializer">Controls how the object will be serialized</param>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }

    /// <summary>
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
            Client? client = jObject.ToObject<Client>(serializer);
            if (client is null) throw new ArgumentNullException($"Could not create the client");
            return client;
        }

        if (type.Equals("Admin"))
        {
            Admin? admin = jObject.ToObject<Admin>(serializer);
            if (admin is null) throw new ArgumentNullException($"Could not create the admin");
            return admin;
        }
        throw new InvalidDataException($"User type {type} is not valid.");
    }

    /// <summary>
    /// Used to make an Employee and ensures their late binding is correct
    /// Creates an employee object and adds the specialties to the employee before returning it
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for an employee object</param>
    /// <returns>An employee with User early binding</returns>
    /// <exception cref="InvalidDataException">In the event that the specialty type is wrong this error is thrown</exception>
    private User IsEmployee(JObject jObject, JsonSerializer serializer)
    {
        Employee? employee = jObject.ToObject<Employee>(serializer);
        if (employee is null) throw new ArgumentNullException($"Could not create the employee");
        JToken? special = jObject["specialties"];
        if (special is null) throw new ArgumentNullException($"Could not find the specialties");
        JArray specialties = (JArray)special;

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
            employee.Specialties.Add(currentTask);
        }
        return employee;
    }

    private MaintenanceTask MakeMaintenanceTask(JToken jT)
    {
        int? type = jT["maintainType"]?.Value<int>();
        if (type is null) throw new ArgumentNullException($"Could not create the maintain type");
        return new MaintenanceTask((MaintainType)(type));
    }
}