using ITDesk;
using ITDesk.ResourceClasses;
using ITDesk.DatabaseClasses;
using Moq;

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
    /// Tests if an empty name in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The name of a resource cannot be an empty string")]
    public void TestConstructor_EmptyName() {
        var mockContext = new Mock<ITDeskContext>();
        ToolKitResource testResource = new ToolKitResource(mockContext.Object, "", GetTestTools());
    }

    /// <summary>
    /// Tests the constructor of the resource
    /// </summary>
    [TestMethod]
    public void TestConstructor() {
        var mockContext = new Mock<ITDeskContext>();
        ToolKitResource testResource = new ToolKitResource(mockContext.Object, "TestToolkitResource", GetTestTools());
    }

    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is not in the worktimes list 
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_ValidTime() {
        var mockContext = new Mock<ITDeskContext>();
        ToolKitResource testResource = new ToolKitResource(mockContext.Object, "TestToolkitResource", GetTestTools());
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
        var mockContext = new Mock<ITDeskContext>();
        List<WorkTime> workTimes = new List<WorkTime>();
        workTimes.Add(new WorkTime(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1)));
        ToolKitResource testResource = new ToolKitResource(mockContext.Object, "TestToolkitResource", GetTestTools());
        testResource.WorkTimes = workTimes;
        // Create a work time that is in between the example work time
        WorkTime conflictingWorkTime = new WorkTime(new DateTime(2024, 6, 1), new DateTime(2024, 9, 1));
        Assert.IsFalse(testResource.CheckAvailability(conflictingWorkTime), "The CheckAvailability method should return false"
        + "if the work time given is conflicting with another work time already in the work times list");
    }

    /// <summary>
    /// Tests the to string method for the desirable result
    /// </summary>
    [TestMethod]
    public void TestToString() {
        var mockContext = new Mock<ITDeskContext>();
        List<WorkTime> workTimes = new List<WorkTime>();
        workTimes.Add(new WorkTime(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1)));
        ToolKitResource testResource = new ToolKitResource(mockContext.Object, "TestToolkitResource", GetTestTools());
        testResource.WorkTimes = workTimes;
        string id = testResource.Id;
        string expected =   $"Id = {id}\n"
                            + "Name = TestToolkitResource\n"
                            + "Time Slots being used = 2024/01/01 00:00:00 - 2025/01/01 00:00:00\n"
                            + "PhillipsHeadScrewDriver\n"
                            + "ZipTies\n"
                            + "Hammer\n"
                            + "PowerDrill";
        Assert.AreEqual(expected, testResource.ToString(), "The ToString method should return the proper string representation in the correct format");
    }

}