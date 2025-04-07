using System.Text;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Class that represents a resource that is used for cleaning, which holds specific cleaning products
/// </summary>
public class CleaningResource : Resource {
    private List<ProductInfo> _products;
    public List<ProductInfo> Products { get => _products; set => _products = value; }
    
    /// <summary>
    /// Constructor for a Cleaning Resource which takes in a list of products
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    /// <param name="products">The products that this cleaning resource keeps</param>
    public CleaningResource(string id, string name, List<WorkTime> workTime, List<ProductInfo> products) : base(id, name, workTime) {
        this._products = products;
    }
    
    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public CleaningResource(){}
    
    /// <summary>
    /// Constructor for a Cleaning Resource that does not take in a list of work times
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="products">The products that this cleaning resource keeps</param>
    public CleaningResource(string id, string name, List<ProductInfo> products) : base(id, name) {
        this._products = products;
    }

    /// <summary>
    /// Copy constructor for the the Cleaning Resource class
    /// </summary>
    /// <param name="other">The cleaning resource that is being copied from</param>
    public CleaningResource(CleaningResource other) : base(other) {
        this._products = DeepCopyProducts(other._products);
    }

    /// <summary>
    /// Creates a deep copy of the list of product info
    /// </summary>
    /// <param name="original">Original list of product info</param>
    /// <returns>Copy of the list of product info</returns>
    private List<ProductInfo> DeepCopyProducts(List<ProductInfo> original) {
        List<ProductInfo> copyList = new();
        foreach(ProductInfo product in original) copyList.Add(new ProductInfo(product));
        return copyList;
    }

    /// <summary>
    /// Lowers the remaining amount of a product in the product list
    /// also does validation to see if the product is in the list or not
    /// </summary>
    /// <param name="product">Product to update</param>
    /// <exception cref="ArgumentException">Thrown when the given product is not in the list</exception>
    public void LowerRemainingAmount(Product product) {
        foreach(ProductInfo productInfo in this._products) {
            if(productInfo.Product == product) {
                int remaining = productInfo.RemainingAmount; 
                productInfo.RemainingAmount = Math.Max(0, remaining-1);
                // Return early
                return;
            }
        }
        throw new ArgumentException("Product was not found in the list.");
    }

    /// <summary>
    /// Returns the string representation for the cleaning resource
    /// </summary>
    /// <returns>String representation of the cleaning resource</returns>
    public override string ToString() {
        return base.ToString() + GetProductsToString();
    }

    /// <summary>
    /// Returns the string representations of all the product info objects in the products list
    /// </summary>
    /// <returns>String representation of the products list</returns>
    private string GetProductsToString() {
        StringBuilder builder = new();
        for(int i = 0; i < this._products.Count; i++) {
            ProductInfo productInfo = this._products[i];
            builder.Append($"\n{i+1}) "+productInfo.ToString());
        } 
        return builder.ToString();
    }

}