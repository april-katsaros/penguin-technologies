namespace ITDesk;

using System.Text.Json;

/// <summary>
/// Author: Tin Tran
/// Class that represents a car resource
/// </summary>
public class CarResource : Resource {
    private double _availableGas;
    public double AvailableGas {
        get => this._availableGas;
        set {
            if(value < 0) throw new ArgumentException("Cannot set available gas to be less than 0.");
            this._availableGas = value;
        }
    }
    private double _gasConsumption;
    public double GasConsumption {
        get => this._gasConsumption;
        set {
            if(value < 0) throw new ArgumentException("Cannot set the gas consumption to be less than zero.");
            this._gasConsumption = value;
        }
    }

    /// <summary>
    /// Constructor for a car resource that takes in the basic resource parameters as well as ones that deal with gas
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    /// <param name="availableGas">Determines the initial amount of available gas</param>
    public CarResource(string id, string name, List<WorkTime> workTimes, double availableGas, double gasConsumption) : base(id, name, workTimes) {
        this.AvailableGas = availableGas;
        this.GasConsumption = gasConsumption;
    }
    
    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public CarResource(){}

    /// <summary>
    /// Constructor for a car resource that does not take in a list of work times
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="availableGas">Determines the initial amount of available gas</param>
    public CarResource(string id, string name, double availableGas, double gasConsumption) : base(id, name) {
        this.AvailableGas = availableGas;
        this.GasConsumption = gasConsumption;

    }

    /// <summary>
    /// Copy constructor for a car resource that takes in another car resource to copy its values
    /// </summary>
    /// <param name="other">The car resource that this is copying from</param>
    public CarResource(CarResource other) : base(other) {
        this.AvailableGas = other._availableGas;
        this.GasConsumption = other._gasConsumption;
    }

    /// <summary>
    /// Gets the gas cost using an api
    /// </summary>
    /// <returns>The cheapest gas cost in montreal</returns>
    public static double? GetGasCost(){
        // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1.result?view=net-8.0
        // .Result blocks the thread until the callApi process is finished
        Dictionary<string, Dictionary<string, string>>? gas_station_and_prices_dict = CallApi().Result;
        if(gas_station_and_prices_dict == null) {
            Console.WriteLine("Could not get the current gas cost.");
            return null;
        }
        // Api is already sorted
        Dictionary<string, string> cheapest_station_and_cost = gas_station_and_prices_dict["0"];
        string cost_string = cheapest_station_and_cost["price"];
        // Remove the cent symbol
        string cost_string_clean = cost_string.Substring(0, cost_string.Length-1);
        return Convert.ToDouble(cost_string_clean);
    }

    /// <summary>
    /// Calls the api that returns gas stations as well as the cost of the gas there
    /// </summary>
    /// <returns>
    /// Dictionary of gas stations in montreal 
    /// {station_index: {station: x, price: x}}
    /// </returns>
    // https://medium.com/bgl-tech/how-to-make-your-first-get-api-call-in-c-net-core-501134ee6e19
    internal static async Task<Dictionary<string, Dictionary<string, string>>>? CallApi() {
        // Calling a small api that I created
        // https://github.com/sntran4/montrealgasprices
        string url = "https://montrealgasprices.vercel.app";
        HttpClient client = new HttpClient();
        HttpResponseMessage response = await client.GetAsync(url);
        if(response.IsSuccessStatusCode) {
            try {
                string jsonString = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(jsonString);
            }
            catch(JsonException) {
                Console.WriteLine("Failed to parse gas cost json.");
            }
        }
        else Console.WriteLine("Failed to get a request from the api");
        return null;
    }

    /// <summary>
    /// Returns the string representation of the car resource
    /// </summary>
    /// <returns>String representation for the car resource</returns>
    public override string ToString() {
        return base.ToString() + $"\nAvailable Gas = {this.AvailableGas}\nGas Consumption = {this.GasConsumption}";
    }

}