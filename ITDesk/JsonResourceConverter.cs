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
    public override Resource ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JObject jObject = JObject.Load(reader);
        if (jObject["resourcetype"] == null) throw new ArgumentNullException($"Found null resourcetype in json resources.json");
        if (jObject["resourcetype"].Value<string>().Equals("ToolKitResource")) return ToolKit(jObject, serializer);
        if (jObject["resourcetype"].Value<string>().Equals("CleaningResource")) return Cleaning(jObject, serializer);
        if (jObject["resourcetype"].Value<string>().Equals("CarResource")) return Car(jObject, serializer);
        throw new InvalidDataException($"Found unknown resourcetype {jObject["resourcetype"]} in json resources.json");
    }
    
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Used to make sure that the late binding of a tool kit is correct
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for a tool kit object</param>
    /// <returns>A Toolkit with Resource early binding</returns>
    private Resource ToolKit(JObject jObject, JsonSerializer serializer) => jObject.ToObject<ToolKitResource>(serializer);

    /// <summary>
    /// Used to make sure that the late binding of a cleaning kit is correct
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for a cleaning kit object</param>
    /// <returns>A CleaningKit with Resource early binding</returns>
    private Resource Cleaning(JObject jObject, JsonSerializer serializer) => jObject.ToObject<CleaningResource>(serializer);
    
    /// <summary>
    /// Used to make sure that the late binding of a car is correct
    /// </summary>
    /// <param name="jObject">The current JSON object</param>
    /// <param name="serializer">decodes the data of the current JSON object for a car object</param>
    /// <returns>A Car with Resource early binding</returns>
    private Resource Car(JObject jObject, JsonSerializer serializer) => jObject.ToObject<CarResource>(serializer);
    
}