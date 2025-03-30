using ITDesk;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to test the various specific functionalities of the event class
/// </summary>
[TestClass]
public class EventTest
{
    /// <summary>
    /// Tests the total cost of an event if the event does not need us to transport to the client
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateTotalCost_Local()
    {
        SetupTask task = new SetupTask();
        task.Hours = 3.5;
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new (DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        };
        ResourceManager rm = new ResourceManager(new List<Resource>
        {
            new ToolKitResource("R1", "Kit", workTimes, new List<Tool>
            {
                Tool.Hammer,
                Tool.PowerDrill
            })
        });
        Event @event = new Event("Test Id", "Client", task, "Test description", "Completed", "Employee", workTimes[0], new List<string>(){"R1"});
        Assert.AreEqual(@event.TotalCost(rm), 201.25);
    }

    /// <summary>
    /// Tests if the total cost of an event if the event requires the employee to transport to the client
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateTotalCost_Remote()
    {
        SetupTask task = new SetupTask();
        task.Hours = 3.5;
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new (DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        };
        ResourceManager rm = new ResourceManager(new List<Resource>
        {
            new CarResource("TestCar", "Car A", workTimes, 80, 2.5)
        });
        Event @event = new Event("TestId", "Client", task, "description", "Completed", "Employee", workTimes[0], new List<string>(){"TestCar"});
        Assert.AreEqual(@event.TotalCost(rm), 600);
    }
}