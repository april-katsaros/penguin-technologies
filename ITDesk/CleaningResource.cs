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
    /// <param name="workTimes">A list of the available work times</param>
    /// <param name="products">The products that this cleaning resource keeps</param>
    public CleaningResource(string id, string name, List<string> workTime, List<ProductInfo> products) {}

    /// <summary>
    /// Lowers the remaining amount of a product in the product list
    /// also does validation to see if the product is in the list or not
    /// </summary>
    /// <param name="product">Product to update</param>
    /// <exception cref="ArgumentException">Thrown when the given product is not in the list</exception>
    public void LowerRemainingAmount(Product product){}
}