namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class that represents a car resource
/// </summary>
public class CarResource : Resource {
    private double _availableGas;
    public double AvailableGas {
        get {
            return this._availableGas;
        }
        set {
            if(value < 0) return new ArgumentException("Cannot set available gas to be less than 0.");
            this._availableGas = value;
        }
    }

    /// <summary>
    /// Constructor for a car resource that takes in the basic resource parameters as well as ones that deal with gas
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    /// <param name="availableGas">Determines the initial amount of available gas</param>
    public CarResource(string id, string name, List<string> workTimes, double availableGas) : base(id, name, workTimes) {
        this.AvailableGas = availableGas;
    }

    /// <summary>
    /// Copy constructor for a car resource that takes in another car resource to copy its values
    /// </summary>
    /// <param name="other">The car resource that this is copying from</param>
    public CarResource(CarResource other) : base(other) {
        this.AvailableGas = other._availableGas;
    }

    /// <summary>
    /// Gets the gas cost using an api
    /// </summary>
    /// <returns>The cheapest gas cost in montreal</returns>
    public static double GetGasCost(){
        // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1.result?view=net-8.0
        // .Result blocks the thread until the callApi process is finished
        Dictionary<string, string>? gas_station_and_prices_dict = _callApi().Result;
        // Api is already sorted
        string cheapest_station_and_cost = gas_station_and_prices_dict["gas_station1"];
        // Get the 2nd part of the value (the cost part)
        string lowest_cost_string = cheapest_station_and_cost.Split(" ")[1];
        // Remove the cent symbol
        string gas_cost_string = lowest_cost_string.Substring(0, lowest_cost_string.Length-1);
        return Convert.ToDouble(gas_cost_string);
    }

    /// <summary>
    /// Calls the api that returns gas stations as well as the cost of the gas there
    /// </summary>
    /// <returns>
    /// Dictionary of gas stations in montreal 
    /// [K:gas_station_index: V:gas_station price of gas]
    /// </returns>
    // reference: https://medium.com/bgl-tech/how-to-make-your-first-get-api-call-in-c-net-core-501134ee6e19
    private static async Task<Dictionary<string, string>>? _callApi() {
        // Calling a small api that I created
        // https://github.com/sntran4/montrealgasprices
        string url = "https://montrealgasprices.vercel.app";
        HttpClient client = new HttpClient();
        HttpResponseMessage response = await client.GetAsync(url);
        if(response.IsSuccessStatusCode) {
            try {
                string jsonString = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString);
            }
            catch(JsonException _) {
                Console.WriteLine("Failed to parse gas cost json.");
            }
        }
        else {
            Console.WriteLine("Failed to get a request from the api");
        }
        return null;
    }

}