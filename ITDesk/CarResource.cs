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
    /// <param name="usedTimeSlot">The time slot that the resource will be reserved for</param>
    /// <param name="gasCost">Determines the cost of gas needed for the resource</param>
    /// <param name="availableGas">Determines the initial amount of available gas</param>
    public CarResource(string id, string name, WorkTime? usedTimeSlot, double gasCost, double availableGas) {}
}