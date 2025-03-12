namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Represents a resource that will be used for tasks 
/// </summary>
public abstract class Resource {
    public string Id {get;}
    public string Name {get;}
    public WorkTime? UsedTimeSlot {get; set;}
    
    /// <summary>
    /// Constructor for the resource class, data usually given by database manager
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="usedTimeSlot">The time slot that the resource will be reserved for</param>
    public Resource(string id, string name, WorkTime? usedTimeSlot) {}

}