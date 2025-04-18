using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ITDesk.DataLoadingClasses;

/// <summary>
/// Author: Khymari Sandy (import) and Tin Tran (export)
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
    /// <exception cref="InvalidDataException">In the case that an invalid task type is put</exception>
    public override Event ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        JObject jObject = JObject.Load(reader);
        
        JToken? task = jObject["@task"];
        if (task is null)
            throw new JsonReaderException("no task found");

        Event? @event = new Event();
        serializer.Populate(jObject.CreateReader(), @event);
        

        @event.Task = task.Value<string>() switch
        {
            "Setup Task" => new SetupTask(),
            "Installation Task" => new InstallationTask(),
            "Repair Task" => new RepairTask(),
            "Maintenance Task" => MakeMaintenanceTask(jObject),
            _ => throw new InvalidDataException($"Unknown task type {jObject["tasks"]}.")
        };
        if (jObject["@date"] != null) {
            @event.Date = new WorkTime(jObject["@date"]["StartTime"].Value<DateTime>(), jObject["@date"]["EndTime"].Value<DateTime>());
        }
        return @event;
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Used to make a maintenance task
    /// </summary>
    /// <param name="jObject"></param>
    /// <returns></returns>
    /// <exception cref="JsonReaderException">When a maintenance type can not be found</exception>
    private MaintenanceTask MakeMaintenanceTask(JObject jObject)
    {
        JToken? token = jObject["tasks"];
        if (token is null)
            throw new JsonReaderException("no task found");
        int? type = token.Value<int>();
        if (type is null)
            throw new JsonReaderException("Invalid maintenance type.");
        return new MaintenanceTask((MaintainType)type);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Exports the event data in the proper JSON format
    /// </summary>
    /// <param name="writer">Generates JSON data</param>
    /// <param name="value">Object that will be serialized</param>
    /// <param name="serializer">Controls how the object will be serialized</param>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) {
        // https://zetbit.tech/categories/asp-dot-net-core/26/mastering-json-in-c-sharp-with-newtonsoft-json
        Event @event = (Event)value;
        JArray resources = @event.Resources == null ? JArray.FromObject(new List<Resource>()) : JArray.FromObject(@event.Resources);
        JObject jo = new JObject {
            {"_id", @event.Id},
            {"_isLocal", @event.IsLocal},
            {"@task", JsonUserConverter.GetTaskName(@event.Task.GetType().Name)},/*
            {"Employee", @event.Employee},
            {"_client", @event.Client},*/
            {"_description", @event.Description},
            {"Resources", resources}/*-,
            {"_location", @event.Location},*/
        };
        //if(!@event.IsLocal) jo.Add("_routeResult", JObject.FromObject(@event.RouteResult));
        /// Adding these fields after so that the json file stays in the right formatting        
        if(GetDate(@event) != null) {
            jo.Add("@date", JObject.FromObject(GetDate(@event)));
        }
        jo.Add("Status", GetStatusIndex(@event));
        jo.WriteTo(writer);
    }

    /// <summary>
    /// Author: Tin Tran
    /// This method is used to get the date of the event and put it in a dictionary so that it can be serialized into JSON
    /// </summary>
    /// <param name="event">The event that will be checked</param>
    /// <returns>Dictionary holding the start and end times</returns>
    private Dictionary<string, DateTimeOffset> GetDate(Event @event) {
        if(@event.Date == null) {
            return null;
        };
        return new Dictionary<string, DateTimeOffset> {
            {"StartTime", @event.Date.StartTime},
            {"EndTime", @event.Date.EndTime}
        };
    }

    /// <summary>
    /// Author: Tin Tran
    /// This method parses the status enum to it's index in the enum
    /// </summary>
    /// <param name="event">The event that the status belongs to</param>
    /// <returns>The index of the status enum</returns>
    /// <exception cref="ArgumentOutOfRangeException">If the given status is invalid</exception>
    private int GetStatusIndex(Event @event) {
        return @event.Status switch {
            Status.ToDo => 0,
            Status.InProgress => 1,
            Status.Completed => 2,
            Status.Overdue => 3,
            Status.Cancelled => 4,
            _ => throw new ArgumentOutOfRangeException(nameof(@event.Status), @event.Status, null)
        };
    }

}