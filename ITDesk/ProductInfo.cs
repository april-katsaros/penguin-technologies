namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class that represents a product and its remaining amount
/// </summary>
public class ProductInfo {
    public Product Product {get;}
    private double? _remainingAmount;
    public double? RemainingAmount {get; set;}

    /// <summary>
    /// Constructor for the productinfo that sets the product type it is and the amount remaining it has
    /// </summary>
    /// <param name="product">The type of product we are tracking</param>
    /// <param name="remainingAmount">The amount to start with</param>
    public ProductInfo(Product product, double? remainingAmount) {}
}