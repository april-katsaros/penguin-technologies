using ITDesk.DatabaseClasses;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Class that represents a car resource
/// </summary>
public class CarResource : Resource {
    private double _availableGas;
    public double AvailableGas {
        get => _context.CarResources.FirstOrDefault(c => c.Id == this.Id).AvailableGas;
        set {
            if(value < 0) throw new ArgumentException("Cannot set available gas to be less than 0.");
            this._availableGas = value;
            _context.SaveChanges();
        }
    }
    private double _gasConsumption;
    public double GasConsumption {
        get => _context.CarResources.FirstOrDefault(c => c.Id == this.Id).GasConsumption;
        set {
            if(value < 0) throw new ArgumentException("Cannot set the gas consumption to be less than zero.");
            this._gasConsumption = value;
            _context.SaveChanges();
        }
    }

    // Could be changed to a mock gas price caller
    public GasPriceCaller GasPriceCaller = new GasPriceCaller();

    /// <summary>
    /// Constructor for a car resource that takes in the basic resource parameters as well as ones that deal with gas
    /// </summary>
    /// <param name="context">The context of the database</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="availableGas">Determines the initial amount of available gas</param>
    /// <param name="gasConsumption">Determines the gas consumption</param>
    public CarResource(ITDeskContext context, string name, double availableGas, double gasConsumption) : base(context, name) {
        _context = context;
        this.AvailableGas = availableGas;
        this.GasConsumption = gasConsumption;
    }
    
    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public CarResource(){}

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