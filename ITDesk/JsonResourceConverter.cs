using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle creating objects for the various types of resources we have
/// https://www.newtonsoft.com/json/help/html/CustomJsonConverter.htm 
/// </summary>
public class JsonResourceConverter : JsonConverter
{
    /// <summary>
    /// Essentially dictates that this can only convert objects that are of the Resource type
    /// </summary>
    /// <param name="objectType">The type of object that the converter is trying to deserialize</param>
    /// <returns>true if the objectType is a Resource, false otherwise</returns>
    public override bool CanConvert(Type objectType) => objectType == typeof(Resource);

    /// <summary>
    /// This is used to read the data from a json and return a resource object from the data within
    /// </summary>
    /// <param name="reader">Used to access serialized data of JSON</param>
    /// <param name="objectType">The type of the object we are trying to convert it to</param>
    /// <param name="existingValue"></param>
    /// <param name="serializer"></param>
    /// <returns>A resource with the proper late binding type</returns>
    /// <exception cref="ArgumentNullException">In the event that there is no value for resourcetype in the JSON, this error is thrown</exception>
    /// <exception cref="InvalidDataException">In the event that the provided resourcetype in the JSON does not exist, this error is thrown</exception>
    public override Resource ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        JObject jObject = JObject.Load(reader);
        JToken? resourceToken = jObject["resourcetype"];
        if (resourceToken is null) throw new ArgumentNullException($"No resourcetype found");
        string? resourcetype = resourceToken.Value<string>();
        if (resourcetype is null) throw new ArgumentNullException($"No value resourcetype found");
        if (resourcetype.Equals("ToolKitResource")) return ToolKit(jObject, serializer);
        if (resourcetype.Equals("CleaningResource")) return Cleaning(jObject, serializer);
        if (resourcetype.Equals("CarResource")) return Car(jObject, serializer);
        throw new InvalidDataException($"Found unknown resourcetype {jObject["resourcetype"]} in json resources.json");
    }

    /// <summary>
    /// Must be implemented to write serialized data to a json file
    /// </summary>
    /// <param name="writer">Generates JSON data</param>
    /// <param name="value">Object that will be serialized</param>
    /// <param name="serializer">Controls how the object will be serialized</param>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Used to make sure that the late binding of a tool kit is correct
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for a tool kit object</param>
    /// <returns>A Toolkit with Resource early binding</returns>
    private Resource ToolKit(JObject jObject, JsonSerializer serializer)
    {
        Resource? resource = new ToolKitResource();
        serializer.Populate(jObject.CreateReader(), resource);
        if (resource is null) throw new NullReferenceException("ToolKit resource is null");
        return resource;
    }

    /// <summary>
    /// Used to make sure that the late binding of a cleaning kit is correct
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for a cleaning kit object</param>
    /// <returns>A CleaningKit with Resource early binding</returns>
    private Resource Cleaning(JObject jObject, JsonSerializer serializer)
    {
        CleaningResource? resource = new CleaningResource();
        serializer.Populate(jObject.CreateReader(), resource);
        if (jObject["@products"] != null)
        {
            List<ProductInfo> products = new List<ProductInfo>();
            foreach (JToken product in jObject["@products"])
            {
                products.Add(new ProductInfo((Product)product["@product"].Value<int>(), product["@remainingAmount"].Value<int>()));
            }
            resource.Products = products; 
        }
        if (resource is null) throw new NullReferenceException("Cleaning resource is null");
        return resource;
    }

    /// <summary>
    /// Used to make sure that the late binding of a car is correct
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for a car object</param>
    /// <returns>A Car with Resource early binding</returns>
    private Resource Car(JObject jObject, JsonSerializer serializer)
    {
        Resource? resource = new CarResource();
        serializer.Populate(jObject.CreateReader(), resource);
        List<WorkTime> workTimes = new List<WorkTime>();
        foreach (JToken worktime in jObject["@workTimes"])
        {
            workTimes.Add(new WorkTime(worktime["StartTime"].Value<DateTime>(), worktime["EndTime"].Value<DateTime>()));
        }
        resource.WorkTimes = workTimes;
        if (resource is null) throw new NullReferenceException("Car resource is null");
        return resource;
    }
    
}