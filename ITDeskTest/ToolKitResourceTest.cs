using ITDesk;
namespace ITDeskTest;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Tool Kit resource class
/// </summary>
[TestClass]
public class ToolKitResourceTest {

    /// <summary>
    /// Creates a sample list of tools to be used in the tests
    /// </summary>
    /// <returns>Sample list of tools</returns>
    private List<Tool> GetTestTools() {
        return new List<Tool>() {
            Tool.PhillipsHeadScrewDriver,
            Tool.ZipTies,
            Tool.Hammer,
            Tool.PowerDrill,
        };
    }

    /// <summary>
    /// Tests if an empty Id in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The Id of a resource cannot be an empty string")]
    public void TestConstructor_EmptyId() {
        ToolKitResource testResource = new ToolKitResource("", "TestToolkitResource", GetTestTools());
    }

    /// <summary>
    /// Tests if an empty name in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The name of a resource cannot be an empty string")]
    public void TestConstructor_EmptyName() {
        ToolKitResource testResource = new ToolKitResource("1", "", GetTestTools());
    }

    /// <summary>
    /// Tests the constructor of the resource
    /// </summary>
    [TestMethod]
    public void TestConstructor() {
        ToolKitResource testResource = new ToolKitResource("1", "TestToolkitResource", GetTestTools());
    }

    /// <summary>
    /// Tests the copy constructor of the resource
    /// </summary>
    [TestMethod]
    public void TestCopyConstructor() {
        ToolKitResource testResource = new ToolKitResource("1", "TestToolkitResource", GetTestTools());
        ToolKitResource copyResource = new ToolKitResource(testResource);
        Assert.AreEqual(testResource.Id, copyResource.Id, "The Id of the copied resource should be the same as the original resource.");
        Assert.AreEqual(testResource.Name, copyResource.Name, "The name of the copied resource should be the same as the original resource.");
        CollectionAssert.AreEqual(testResource.WorkTimes, copyResource.WorkTimes, "The work times of the copied resource should be the same as the original resource.");
        CollectionAssert.AreEqual(testResource.Tools, copyResource.Tools, "The tools of the copied resource should be the same as the original resource.");
    }

    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is available in the worktimes list 
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_ValidTime() {
        ToolKitResource testResource = new ToolKitResource("1", "TestToolkitResource", GetTestTools());
        DateTime startTime = new DateTime(2024, 1, 1);
        DateTime endTime = new DateTime(2025, 1, 1);
        WorkTime testWorkTime = new WorkTime(startTime, endTime);
        Assert.IsTrue(testResource.CheckAvailability(testWorkTime), "A work time should be available if there is no conflicting work time in the work times list.");
    }
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is unavailable in the worktimes list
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

    [TestMethod]
    public void TestToString() {
        List<WorkTime> workTimes = new List<WorkTime>();
        workTimes.Add(new WorkTime(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1)));
        CleaningResource testResource = new CleaningResource("1", "TestCleaningResource", workTimes, GetTestProducts());
        string expected =   "Id = 1\n"
                            + "Name = TestCleaningResource\n"
                            + "Time Slots being used = 1/1/2024 12:00:00 AM - 1/1/2025 12:00:00 AM\n"
                            + "1) Product Type: CompressedAir, Amount Remaining: 5\n"
                            + "2) Product Type: ThermalPaste, Amount Remaining: 10\n"
                            + "3) Product Type: MicroFiberCloth, Amount Remaining: 15\n"
                            + "4) Product Type: IsopropylAlcohol, Amount Remaining: 20";
        Assert.AreEqual(expected, testResource.ToString(), "The ToString method should return the proper string representation in the correct format");
    }

}