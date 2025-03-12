namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class that represents a resource that is used for cleaning, which holds specific cleaning products
/// </summary>
public class CleaningResource : Resource {
    private List<ProductInfo> products;
    /// <summary>
    /// Constructor for a Cleaning Resource which takes in a list of products
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="usedTimeSlot">The time slot that the resource will be reserved for</param>
    /// <param name="products">The products that this cleaning resource keeps</param>
    public CleaningResource(string id, string name, WorkTime? usedTimeSlot, List<ProductInfo> products) {}
}