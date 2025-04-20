using System.Text;
using ITDesk.DatabaseClasses;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Class that represents a resource that is used for cleaning, which holds specific cleaning products
/// </summary>
public class CleaningResource : Resource {
    private List<ProductInfo> _products = new();
    public List<ProductInfo> Products {
        get => _context.ProductInfos.Where(p => p.CleaningResource == this).ToList();
        set {
            if(value == null) throw new ArgumentException("The products cannot be null.");
            this._products = value;
            _context.SaveChanges();
        }
    }
    
    /// <summary>
    /// Constructor for a Cleaning Resource which takes in a list of products
    /// </summary>
    /// <param name="context">The context of the database</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="products">The products that this cleaning resource keeps</param>
    public CleaningResource(ITDeskContext context, string name, List<ProductInfo> products) : base(context, name) {
        this.Products = products;
    }
    
    /// <summary>
    /// Empty constructor needed for EF
    /// </summary>
    public CleaningResource(){}

    /// <summary>
    /// Lowers the remaining amount of a product in the product list
    /// also does validation to see if the product is in the list or not
    /// </summary>
    /// <param name="product">Product to update</param>
    /// <exception cref="ArgumentException">Thrown when the given product is not in the list</exception>
    public void LowerRemainingAmount(Product product) {
        foreach(ProductInfo productInfo in Products) {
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
        for(int i = 0; i < Products.Count; i++) {
            ProductInfo productInfo = Products[i];
            builder.Append($"\n{i+1}) "+productInfo.ToString());
        } 
        return builder.ToString();
    }

}