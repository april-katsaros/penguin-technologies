using ITDesk.UserClasses;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ITDesk.DataLoadingClasses;

/// <summary>
/// Author: Tin Tran
/// This class is used to convert passwords to and from JSON
/// https://www.newtonsoft.com/json/help/html/CustomJsonConverter.htm 
/// </summary>
public class JsonPasswordConverter : JsonConverter
{
    /// <summary>
    /// Lets the converter know that it can only convert Password objects
    /// </summary>
    /// <param name="objectType">The type of the object that we want to convert</param>
    /// <returns>True if it matches the condition</returns>
    public override bool CanConvert(Type objectType) => objectType == typeof(Password);

    /// <summary>
    /// Reads the JSON data and converts it to a Password object
    /// Converts the base64 strings back to byte arrays
    /// </summary>
    /// <param name="reader">Used to access serialized data of JSON</param>
    /// <param name="objectType">he type of the object we are trying to convert it to</param>
    /// <param name="value">The object</param>
    /// <param name="serializer">The serializer that is being used</param>
    /// <returns>A parsed password</returns>
    public override Password ReadJson(JsonReader reader, Type objectType, object? value, JsonSerializer serializer) {
        JObject jObject = JObject.Load(reader);
        string userId = jObject["UserId"].Value<string>();
        byte[] hash = Convert.FromBase64String(jObject["Hash"].Value<string>());
        byte[] salt = Convert.FromBase64String(jObject["Salt"].Value<string>());
        return new Password(userId, hash, salt);
    }

    /// <summary>
    /// Writes the password object to JSON format, converting the byte arrays to base64 strings
    /// </summary>
    /// <param name="writer">Generates JSON data</param>
    /// <param name="value">Object that will be serialized</param>
    /// <param name="serializer">Controls how the object will be serialized</param>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) {
        Password password = (Password)value;
        JObject jObject = new JObject {
            { "UserId", password.UserId },
            { "Hash", Convert.ToBase64String(password.Hash) },
            { "Salt", Convert.ToBase64String(password.Salt) }
        };
        jObject.WriteTo(writer);
    }

}