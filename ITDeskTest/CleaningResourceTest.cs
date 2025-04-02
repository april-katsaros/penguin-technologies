using ITDesk;
using ITDesk.ResourceClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Cleaning resource class
/// </summary>
[TestClass]
public class CleaningResourceTest {

    /// <summary>
    /// Creates a sample list of products to be used in the tests
    /// </summary>
    /// <returns>Sample list of products</returns>
    private List<ProductInfo> GetTestProducts() {
        return new List<ProductInfo>() {
            new ProductInfo(Product.CompressedAir, 5),
            new ProductInfo(Product.ThermalPaste, 10),
            new ProductInfo(Product.MicroFiberCloth, 15),
            new ProductInfo(Product.IsopropylAlcohol, 20),
        };
    }

    /// <summary>
    /// Tests if an empty Id in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The Id of a resource cannot be an empty string")]
    public void TestConstructor_EmptyId() {
        CleaningResource testResource = new CleaningResource("", "TestCleaningResource", GetTestProducts());
    }

    /// <summary>
    /// Tests if an empty name in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The name of a resource cannot be an empty string")]
    public void TestConstructor_EmptyName() {
        CleaningResource testResource = new CleaningResource("1", "", GetTestProducts());
    }

    /// <summary>
    /// Tests the constructor of the resource
    /// </summary>
    [TestMethod]
    public void TestConstructor() {
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", GetTestProducts());
    }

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
        Assert.AreEqual(testResource.WorkTimes.Count, copyResource.WorkTimes.Count, "The amount of work times of the copied resource should be the same as the original resource.");
        // Products will not be the same as they are deep copied
        Assert.AreEqual(testResource.Products.Count, copyResource.Products.Count, "The amount of products of the copied resource should be the same as the original resource.");
    }

    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is not in the worktimes list 
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_ValidTime() {
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", GetTestProducts());
        DateTime startTime = new DateTime(2024, 1, 1);
        DateTime endTime = new DateTime(2025, 1, 1);
        WorkTime testWorkTime = new WorkTime(startTime, endTime);
        Assert.IsTrue(testResource.CheckAvailability(testWorkTime), "A work time should be available if there is no conflicting work time in the work times list.");
    }
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is conflicting in the worktimes list
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_InvalidTime() {
        List<WorkTime> workTimes = new List<WorkTime>();
        workTimes.Add(new WorkTime(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1)));
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", workTimes, GetTestProducts());
        // Create a work time that is in between the example work time
        WorkTime conflictingWorkTime = new WorkTime(new DateTime(2024, 6, 1), new DateTime(2024, 9, 1));
        Assert.IsFalse(testResource.CheckAvailability(conflictingWorkTime), "The CheckAvailability method should return false"
        + "if the work time given is conflicting with another work time already in the work times list");
    }

    /// <summary>
    /// Tests the remaining amount of a product after calling the lower remaining amount method of the cleaning resource class
    /// </summary>
    [TestMethod]
    public void TestLowerRemainingAmount() {
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", new List<ProductInfo>(){new ProductInfo(Product.CompressedAir, 5)});
        testResource.LowerRemainingAmount(Product.CompressedAir);
        // There are 5 compressed air in the list, so after lowering it, there should be 4 left
        int expected = 4;
        Assert.AreEqual(expected, testResource.Products[0].RemainingAmount, "The remaining amount of the product should be 4 after lowering it by 1.");
    }

    /// <summary>
    /// Tests if the remaining amount stays at zero after calling the lower remaining amount method on a product
    /// that is already at zero amount remaining
    /// </summary>
    [TestMethod]
    public void TestLowerRemainingAmount_RemainingAmountAlreadyZero() {
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", new List<ProductInfo>(){new ProductInfo(Product.CompressedAir, 0)});
        testResource.LowerRemainingAmount(Product.CompressedAir);
        int expected = 0;
        Assert.AreEqual(expected, testResource.Products[0].RemainingAmount, "The remaining amount of the product should stay at zero.");
    }

    /// <summary>
    /// Tests the to string method for the desirable result
    /// </summary>
    [TestMethod]
    public void TestToString() {
        List<WorkTime> workTimes = new List<WorkTime>();
        workTimes.Add(new WorkTime(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1)));
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", workTimes, GetTestProducts());
        string expected =   "Id = 1\n"
                            + "Name = TestCleaningResource\n"
                            + "Time Slots being used = 2024-01-01 00:00:00 - 2025-01-01 00:00:00\n"
                            + "1) Product Type: CompressedAir, Amount Remaining: 5\n"
                            + "2) Product Type: ThermalPaste, Amount Remaining: 10\n"
                            + "3) Product Type: MicroFiberCloth, Amount Remaining: 15\n"
                            + "4) Product Type: IsopropylAlcohol, Amount Remaining: 20";
        Assert.AreEqual(expected, testResource.ToString(), "The ToString method should return the proper string representation in the correct format");
    }

}