namespace ITDesk.ResourceClasses;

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

    // Could be changed to a mock gas price caller
    public GasPriceCaller GasPriceCaller = new GasPriceCaller();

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
    /// Gets the gas cost by using the gas price caller
    /// </summary>
    /// <returns>The cheapest gas cost in montreal</returns>
    public double? GetGasCost() =>  GasPriceCaller.GetGasCost();

    /// <summary>
    /// Returns the string representation of the car resource
    /// </summary>
    /// <returns>String representation for the car resource</returns>
    public override string ToString() {
        return base.ToString() + $"\nAvailable Gas = {this.AvailableGas}\nGas Consumption = {this.GasConsumption}";
    }

}