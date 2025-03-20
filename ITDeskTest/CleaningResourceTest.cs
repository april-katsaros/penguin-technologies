namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Tool Kit resource class
/// </summary>
[TestClass]
public class ToolKitResourceTest {
    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is available in the worktimes list 
    /// </summary>
    [TestMethod]
    public void Check_Availability_With_Valid_Time(){}
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is unavailable in the worktimes list
    /// </summary>
    [TestMethod]
    public void Check_Availability_With_Invalid_Time(){}

    /// <summary>
    /// Tests if a product's remaining amount stored in the productInfo class gets updated
    /// </summary>
    [TestMethod]
    public void Lower_Remaining_Amount_Not_Zero(){}

    /// <summary>
    /// Tests to see if an ArgumentException gets thrown in the case that the given product is not in the products list
    /// </summary>
    [TestMethod]
    public void Lower_Remaining_Amount_Product_Not_In_List(){}

}