namespace ITDeskTest;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Cleaning resource class
/// </summary>
[TestClass]
public class CleaningResourceTest {
    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is available in the worktimes list 
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_ValidTime(){}
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is unavailable in the worktimes list
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_InvalidTime(){}

    /// <summary>
    /// Tests if a product's remaining amount filed in the productInfo class gets updated
    /// </summary>
    [TestMethod]
    public void TestLowerRemainingAmount_Success(){}

    /// <summary>
    /// Tests to see if an ArgumentException gets thrown in the case that the given product is not in the products list
    /// </summary>
    [TestMethod]
    public void TestLowerRemainingAmount_ProductNotInList(){}

}