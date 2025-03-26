using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle creating objects for an event
/// https://www.newtonsoft.com/json/help/html/CustomJsonConverter.htm 
/// </summary>
public class JsonEventConverter : JsonConverter
{
    /// <summary>
    /// Author: Khymari Sandy
    /// Essentially dictates that this can only convert objects that are of the Event type
    /// </summary>
    /// <param name="objectType">The type of object that the converter is trying to deserialize</param>
    /// <returns>true if the objectType is an Event, false otherwise</returns>
    public override bool CanConvert(Type objectType) => objectType == typeof(Event);

    /// <summary>
    /// Author: Khymari Sandy
    /// This is used to read a json file and create an event from it
    /// </summary>
    /// <param name="reader">Used to access serialized data of JSON</param>
    /// <param name="objectType">The type of the object we are trying to convert it to</param>
    /// <param name="existingValue"></param>
    /// <param name="serializer"></param>
    /// <returns>An Event with all desired data from the JSON</returns>
    /// <exception cref="NotImplementedException">In the case that an invalid task type is put</exception>
    public override Event ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JObject jObject = JObject.Load(reader);
        
        Event @event  = jObject.ToObject<Event>(serializer);

        Task eventTask = jObject["tasks"].Value<string>() switch
        {
            "Setup Task" => new SetupTask(),
            "Installation Task" => new InstallationTask(),
            "Repair Task" => new RepairTask(),
            "Maintenance Task" => new MaintenanceTask((MaintainType)jObject["maintenancetype"].Value<int>()),
            _ => throw new NotImplementedException($"Unknown task type {jObject["tasks"]}.")
        };
        @event.Task = eventTask;
        return @event;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}