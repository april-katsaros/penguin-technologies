namespace ITDeskTest;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Cleaning resource class
/// </summary>
[TestClass]
public class CleaningResourceTest {

    /// <summary>
    /// Tests the copy constructor of the resource
    /// </summary>
    [TestMethod]
    public void TestCopyConstructor() {
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", GetTestProducts());
        CleaningResource copyResource = new CleaningResource(testResource);
        Assert.AreEqual(testResource.Id, copyResource.Id, "The Id of the copied resource should be the same as the original resource.");
        Assert.AreEqual(testResource.Name, copyResource.Name, "The name of the copied resource should be the same as the original resource.");
        // Work times will not be the same as they are deep copied
        Assert.AreEqual(testResource.WorkTimes.Length, copyResource.WorkTimes.Length, "The amount of work times of the copied resource should be the same as the original resource.");
        // Products will not be the same as they are deep copied
        Assert.AreEqual(testResource.Products.Length, copyResource.Products.Length, "The amount of products of the copied resource should be the same as the original resource.");
    }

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