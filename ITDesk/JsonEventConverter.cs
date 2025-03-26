using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ITDesk;

public class JsonEventConverter : JsonConverter
{
    public override bool CanConvert(Type objectType) => objectType == typeof(Event);

    public override Event ReadJson(JsonReader reader, Type objectType, Event existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        JObject jObject = JObject.Load(reader);
        
        
    }
}