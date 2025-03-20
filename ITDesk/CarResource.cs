namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class that represents a car resource
/// </summary>
public class CarResource : Resource {
    private double _gasCost;
    public double GasCost {get; set;}
    private double _availableGas;
    public double AvailableGas {get; set;}

    /// <summary>
    /// Constructor for a car resource that takes in the basic resource parameters as well as ones that deal with gas
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    /// <param name="availableGas">Determines the initial amount of available gas</param>
    public CarResource(string id, string name, List<string> workTimes, double availableGas) {}

    /// <summary>
    /// Calculates the gas cost using an api
    /// </summary>
    /// <returns>The calculated gas cost</returns>
    public double CalculateGasCost(){}
}