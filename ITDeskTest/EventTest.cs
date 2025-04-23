using ITDesk;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using Microsoft.EntityFrameworkCore;
using Moq;

// namespace ITDeskTest;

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
        // Arrange: Set up mock DbContext and mock work times
        var mockContext = new Mock<ITDeskContext>();

        // Create mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"),DateTime.Parse("2025-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";

        // Mock DbSet<WorkTime> for WorkTimes in the DbContext
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(c => c.WorkTime).Returns(mockWorkTimeSet.Object);

        // Create mock Resources (e.g., ToolKitResource)
        var resources = new List<Resource>
        {
            new ToolKitResource(mockContext.Object, "Kit", new List<Tool> { Tool.Hammer, Tool.PowerDrill })
        };

        // Mock DbSet<Resource> for Resources in the DbContext
        var mockResourceSet = new Mock<DbSet<Resource>>();
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.Provider).Returns(resources.AsQueryable().Provider);
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.Expression).Returns(resources.AsQueryable().Expression);
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.ElementType).Returns(resources.AsQueryable().ElementType);
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.GetEnumerator()).Returns(resources.GetEnumerator());

        mockContext.Setup(c => c.Resources).Returns(mockResourceSet.Object);
        
        var tasks = new List<ITDesk.EventClasses.Task>
        {
            new SetupTask { Id = "Task1" }
        };

        // Mock DbSet<Task> for Tasks in the DbContext
        var mockTaskSet = new Mock<DbSet<ITDesk.EventClasses.Task>>();
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Provider).Returns(tasks.AsQueryable().Provider);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Expression).Returns(tasks.AsQueryable().Expression);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.ElementType).Returns(tasks.AsQueryable().ElementType);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.GetEnumerator()).Returns(tasks.GetEnumerator());

        mockContext.Setup(c => c.Tasks).Returns(mockTaskSet.Object);

        // Create ResourceManager with the mock context
        ResourceManager rm = new ResourceManager(mockContext.Object);

        // Create Event with WorkTimeId instead of WorkTime
        Event @event = new Event(
            mockContext.Object,
            "Client", 
            "Task1", 
            "Test description", 
            "Completed", 
            "Employee", 
            "1",  // Use the WorkTimeId instead of the WorkTime object
            new List<string> { resources[0].Id }  // Use the resource ID
        );

        // Act: Calculate the total cost
        double totalCost = @event.TotalCost(rm);

        // Assert: Verify that the total cost matches the expected value
        Assert.AreEqual(172.5, totalCost);
    }

    /// <summary>
    /// Tests if the total cost of an event if the event requires the employee to transport to the client
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateTotalCost_Remote()
    {
        // Arrange: Set up mock DbContext and mock work times
        var mockContext = new Mock<ITDeskContext>();

        // Create mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"),DateTime.Parse("2025-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";

        // Mock DbSet<WorkTime> for WorkTimes in the DbContext
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(c => c.WorkTime).Returns(mockWorkTimeSet.Object);

        // Create mock Tasks (e.g., SetupTask)
        var tasks = new List<ITDesk.EventClasses.Task>
        {
            new SetupTask { Id = "Task1" }
        };

        // Mock DbSet<Task> for Tasks in the DbContext
        var mockTaskSet = new Mock<DbSet<ITDesk.EventClasses.Task>>();
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Provider).Returns(tasks.AsQueryable().Provider);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Expression).Returns(tasks.AsQueryable().Expression);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.ElementType).Returns(tasks.AsQueryable().ElementType);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.GetEnumerator()).Returns(tasks.GetEnumerator());

        mockContext.Setup(c => c.Tasks).Returns(mockTaskSet.Object);

        // Create mock Resources (e.g., CarResource)
        var resources = new List<Resource>
        {
            new CarResource(mockContext.Object, "Car A", 80, 0.086)
        };

        // Mock DbSet<Resource> for Resources in the DbContext
        var mockResourceSet = new Mock<DbSet<Resource>>();
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.Provider).Returns(resources.AsQueryable().Provider);
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.Expression).Returns(resources.AsQueryable().Expression);
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.ElementType).Returns(resources.AsQueryable().ElementType);
        mockResourceSet.As<IQueryable<Resource>>().Setup(m => m.GetEnumerator()).Returns(resources.GetEnumerator());

        mockContext.Setup(c => c.Resources).Returns(mockResourceSet.Object);

        // Create ResourceManager with the mock context
        ResourceManager rm = new ResourceManager(mockContext.Object);

        // Mocking MapsApi.RouteResult
        var rR = new MapsApi.RouteResult
        {
            Distance = 4919,
            Duration = "14 mins"
        };
        // Create Event with taskId instead of task
        Event @event = new MoqRemoteEvent(
            mockContext.Object,
            "Client", 
            "Task1",  // Use the taskId instead of creating the task directly
            "description", 
            "Location",
            "Completed", 
            "Employee", 
            "1",  // Use the WorkTimeId instead of the WorkTime object
            new List<string> { resources[0].Id },  // Use the resource ID
            rR
        );
        rR.RemoteEvent = (MoqRemoteEvent)@event;
        var routeresults = new List<MapsApi.RouteResult>
        {
            rR
        }.AsQueryable();
        var mockRouteResultSet = new Mock<DbSet<MapsApi.RouteResult>>();
        mockRouteResultSet.As<IQueryable<MapsApi.RouteResult>>().Setup(m => m.Provider).Returns(routeresults.Provider);
        mockRouteResultSet.As<IQueryable<MapsApi.RouteResult>>().Setup(m => m.Expression).Returns(routeresults.AsQueryable().Expression);
        mockRouteResultSet.As<IQueryable<MapsApi.RouteResult>>().Setup(m => m.ElementType).Returns(routeresults.AsQueryable().ElementType);
        mockRouteResultSet.As<IQueryable<MapsApi.RouteResult>>().Setup(m => m.GetEnumerator()).Returns(routeresults.GetEnumerator());
        mockContext.Setup(c => c.RouteResults).Returns(mockRouteResultSet.Object);
        
        Assert.AreEqual(1, mockContext.Object.RouteResults.ToList().Count);
        // Act: Calculate the total cost
        double totalCost = @event.TotalCost(rm);

        // Assert: Verify that the total cost matches the expected value
        Assert.AreEqual(188.6, totalCost);
    }
}
