using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ITDesk.DatabaseClasses;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Class that represents a product and its remaining amount
/// </summary>
public class ProductInfo {
    [MaxLength(48)]
    public string Id {get; set;}
    [Required]
    public Product Product {get; init;}
    [NotMapped]
    private int _remainingAmount;
    [Required]
    public int RemainingAmount {
        get => _remainingAmount;
        set {
            if(value < 0) throw new ArgumentException("Cannot set the remaining amount to be less than 0.");
            _remainingAmount = value;
            _context.SaveChanges();
        }
    }
    
    [MaxLength(45)]
    public string CleaningResourceId {get; set;}
    public CleaningResource CleaningResource {get; set;}
    private ITDeskContext _context;

    /// <summary>
    /// Constructor for the productinfo that sets the product type it is and the amount remaining it has
    /// </summary>
    /// <param name="context">The context of the database</param>
    /// <param name="product">The type of product we are tracking</param>
    /// <param name="remainingAmount">The amount to start with</param>
    public ProductInfo(ITDeskContext context, Product product, int remainingAmount) {
        _context = context;
        Id = $"ProductInfo_{Guid.NewGuid()}";
        this.Product = product;
        this.RemainingAmount = remainingAmount;
    }

    /// <summary>
    /// Returns the string representation of the product info class
    /// </summary>
    /// <returns>String representation of the product info</returns>
    public override string ToString() {
        return $"Product Type: {this.Product}, Amount Remaining: {this.RemainingAmount}";
    }

}