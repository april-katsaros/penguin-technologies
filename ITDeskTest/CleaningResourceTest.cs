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
    public void TestCheckAvailability(){}
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is unavailable in the worktimes list
    /// </summary>
    [TestMethod]
    public void TestCheckAvailabilityInvalidTime(){}

    /// <summary>
    /// Tests if a product's remaining amount filed in the productInfo class gets updated
    /// </summary>
    [TestMethod]
    public void TestLowerRemainingAmountSuccess(){}

    /// <summary>
    /// Tests to see if an ArgumentException gets thrown in the case that the given product is not in the products list
    /// </summary>
    [TestMethod]
    public void TestUpdateRemainingAmountProductNotInList(){}

}