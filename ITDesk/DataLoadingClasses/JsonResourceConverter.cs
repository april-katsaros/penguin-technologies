using ITDesk.ResourceClasses;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ITDesk.DataLoadingClasses;

/// <summary>
/// Author: Khymari Sandy (import) and Tin Tran (export)
/// This class is used to handle creating objects for the various types of resources we have
/// https://www.newtonsoft.com/json/help/html/CustomJsonConverter.htm 
/// </summary>
public class JsonResourceConverter : JsonConverter
{
    /// <summary>
    /// Author: Khymari Sandy
    /// Essentially dictates that this can only convert objects that are of the Resource type
    /// </summary>
    /// <param name="objectType">The type of object that the converter is trying to deserialize</param>
    /// <returns>true if the objectType is a Resource, false otherwise</returns>
    // https://stackoverflow.com/questions/8699053/how-to-check-if-a-class-inherits-another-class-without-instantiating-it
    public override bool CanConvert(Type objectType) => typeof(Resource).IsAssignableFrom(objectType);

    /// <summary>
    /// Author: Khymari Sandy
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
    /// Author: Tin Tran
    /// Exports the resource data in the proper JSON format
    /// </summary>
    /// <param name="writer">Generates JSON data</param>
    /// <param name="value">Object that will be serialized</param>
    /// <param name="serializer">Controls how the object will be serialized</param>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) {
        // https://zetbit.tech/categories/asp-dot-net-core/26/mastering-json-in-c-sharp-with-newtonsoft-json
        Resource resource = (Resource)value;
        string typeName = resource.GetType().Name;
        JObject jo = new JObject {
            {"resourcetype", typeName },
            {"Id", resource.Id },
            {"Name", resource.Name },
        };
        AddExtraFields(typeName, resource, jo);
        if(resource.WorkTimes != null  && resource.WorkTimes.Count != 0) AddWorkTimes(resource, jo);
        jo.WriteTo(writer);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds the extra fields that are required in each resource class
    /// </summary>
    /// <param name="typeName">Uses the type name to check which extra fields needs to be added</param>
    /// <param name="resource">The resource that the data will be added from</param>
    /// <param name="jo">The JObject that the extra fields will be added to</param>
    private void AddExtraFields(string typeName, Resource resource, JObject jo) {
        switch (typeName) {
            case "ToolKitResource":
                AddTools(resource, jo);
                break;
            case "CleaningResource":
                AddProducts(resource, jo);
                break;
            case "CarResource":
                AddGasFields(resource, jo);
                break;
        };
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds the tools of a toolkit resource to the JSON object
    /// </summary>
    /// <param name="resource">The resource where the fields we be taken from</param>
    /// <param name="jo">The JObject that the extra tools will be added to</param>
    private void AddTools(Resource resource, JObject jo) {
        List<string> toolStrings = new List<string>();
        foreach(Tool tool in ((ToolKitResource)resource).Tools) toolStrings.Add(tool.ToString());
        jo.Add("_tools", JToken.FromObject(toolStrings));
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds the products of a cleaning resource to the JSON object
    /// </summary>
    /// <param name="resource">The resource where the fields we be taken from</param>
    /// <param name="jo">The JObject that the extra products will be added to</param>
    private void AddProducts(Resource resource, JObject jo) {
        List<Dictionary<string, int>> products = new List<Dictionary<string, int>>();
        foreach(ProductInfo product in ((CleaningResource)resource).Products) {
            Dictionary<string, int> productDict = new Dictionary<string, int>();
            productDict.Add("@product", GetProductIndex(product));
            productDict.Add("@remainingAmount", product.RemainingAmount);
            products.Add(productDict);
        }
        jo.Add("@products", JToken.FromObject(products));
    }

    /// <summary>
    /// Author: Tin Tran
    /// Converts the product to an index that is used in the JSON file
    /// </summary>
    /// <param name="productInfo">The productInfo object that holds the product</param>
    /// <returns>The index of the product in the enum class</returns>
    private int GetProductIndex(ProductInfo productInfo) {
        Product product = productInfo.Product;
        return product switch {
            Product.CompressedAir => 0,
            Product. ThermalPaste => 1,
            Product.MicroFiberCloth => 2,
            Product.IsopropylAlcohol => 3,
            _ => -1
        };
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds the worktimes of a resource to the JSON object
    /// </summary>
    /// <param name="resource">The resource where the fields we be taken from</param>
    /// <param name="jo">The JObject that the work times will be added to</param>
    private void AddWorkTimes(Resource resource, JObject jo) {
        List<Dictionary<string, string>> workTimes = new List<Dictionary<string, string>>();
        foreach(WorkTime workTime in resource.WorkTimes) {
            Dictionary<string, string> workTimeDict = new Dictionary<string, string>();
            workTimeDict.Add("StartTime", workTime.StartTime.ToString("yyyy-MM-ddTHH:mm:ss"));
            workTimeDict.Add("EndTime", workTime.EndTime.ToString("yyyy-MM-ddTHH:mm:ss"));
            workTimes.Add(workTimeDict);
        }
        jo.Add("@workTimes", JToken.FromObject(workTimes));
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds the available gas of the car resource to the JSON object
    /// </summary>
    /// <param name="resource">The resource where the fields we be taken from</param>
    /// <param name="jo">The JObject that the work times will be added to</param>
    private void AddGasFields(Resource resource, JObject jo) {
        CarResource carResource = (CarResource)resource;
        jo.Add("AvailableGas", carResource.AvailableGas);
        jo.Add("GasConsumption", carResource.GasConsumption);
    }

    /// <summary>
    /// Author: Khymari Sandy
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
    /// Author: Khymari Sandy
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
    /// Author: Khymari Sandy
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