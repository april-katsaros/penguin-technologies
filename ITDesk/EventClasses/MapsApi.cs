using System.Text.Json;

namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to retrieve the distance and time for us to go to a clients address from Dawson College
/// https://developers.google.com/maps/documentation/routes/get-api-key-v2?setupProd=configure
/// https://googleapis.dev/dotnet/Google.Maps.Routing.V2/latest/api/Google.Maps.Routing.V2.RoutesClient.html
/// </summary>
public class MapsApi
{
    static readonly HttpClient client = new HttpClient();
    readonly string? API_KEY = Environment.GetEnvironmentVariable("GOOGLE_API_KEY");
    private const string DAWSON_ORIGIN_LAT = "45.4895939";
    private const string DAWSON_ORIGIN_LON = "-73.5880107";

    /// <summary>
    /// Finds the distance and duration for an employee to go to a given location
    /// </summary>
    /// <param name="destination">The location we wish to go to</param>
    /// <returns>A RouteResult containing the duration and distance in meters</returns>
    public async Task<RouteResult?> GetRouteResults(string destination)
    {
        try
        {
            var (destLat, destLon) = await GetLocation(destination);

            return await GetRoute(destLat, destLon);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
    
    /// <summary>
    /// This method is used to get the longitude and latitude of the clients address
    /// </summary>
    /// <param name="address">The address of the client</param>
    /// <returns>The latitude and longitude in a tuple</returns>
    /// <exception cref="Exception">If the longitude and latitiude could not be discovered, this exception is thrown</exception>
    private async Task<(double latitude, double longitude)> GetLocation(string address)
    {
        string url = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={API_KEY}";
        
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        using var responseStream = await response.Content.ReadAsStreamAsync();
        using var jsonDoc = await JsonDocument.ParseAsync(responseStream);
        
        var root = jsonDoc.RootElement;
        
        if (root.GetProperty("status").GetString() != "OK") throw new Exception("Could not geocode the address");
        
        var location = root.GetProperty("results")[0].GetProperty("navigation_points")[0].GetProperty("location");
        
        double latitude = location.GetProperty("latitude").GetDouble();
        double longitude = location.GetProperty("longitude").GetDouble();
        
        return (latitude, longitude);
    }

    /// <summary>
    /// This method creates q request from the longitude and latitude of a given location to determine its distance and
    /// travel time from Dawson
    /// </summary>
    /// <param name="destinationLatitude">The destinations latitude</param>
    /// <param name="destinationLongitude">The destinations longitude</param>
    /// <returns>A RouteResult that contains the duration and destination</returns>
    /// <exception cref="Exception">If a route could not be discovered, this exception is thrown</exception>
    private async Task<RouteResult> GetRoute(double destinationLatitude, double destinationLongitude)
    {
        string url =
            $"https://maps.googleapis.com/maps/api/distancematrix/json?origins={DAWSON_ORIGIN_LAT},{DAWSON_ORIGIN_LON}&destinations={destinationLatitude},{destinationLongitude}&mode=driving&key={API_KEY}";
        HttpResponseMessage response = await client.GetAsync(url);

        response.EnsureSuccessStatusCode();
        using var responseStream = await response.Content.ReadAsStreamAsync();
        using var jsonDoc = await JsonDocument.ParseAsync(responseStream);
        var root = jsonDoc.RootElement;
        var elements = root.GetProperty("rows")[0].GetProperty("elements")[0];
        var distance = elements.GetProperty("distance").GetProperty("value").GetInt32();
        var duration = elements.GetProperty("duration").GetProperty("text").GetString();

        return new RouteResult()
        {
            Distance = distance,
            Duration = duration,
        };
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Simply needed to store data of a route
    /// </summary>
    public class RouteResult
    {
        public string Id { get; set; } = $"Route_{Guid.NewGuid()}";
        public string Duration { get; init; }
        public int Distance { get; init; }
        
        public string RemoteEventId { get; set; }
        public RemoteEvent RemoteEvent { get; init; } = null!;

        /// <summary>
        /// Checks if two route results are the same
        /// </summary>
        /// <param name="other">The other routeresult to compare to</param>
        /// <returns></returns>
        public bool Equals(RouteResult? other)
        {
            if (other is null) return false;
            
            if (other.Duration.Equals(Duration) && other.Distance == Distance) return true;
            return false;
        }

        /// <summary>
        /// A readable string for a route result
        /// </summary>
        /// <returns>A readable string</returns>
        public override string ToString()
        {
            return $"Distance: {Distance}, Duration: {Duration}";
        }
    }
}