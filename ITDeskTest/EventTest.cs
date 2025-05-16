using ITDesk;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using ITDesk.UserClasses;
using ITDesk.ResourceClasses;
using Microsoft.EntityFrameworkCore;
using Moq;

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
            new ToolKitResource("Kit", new List<Tool> { Tool.Hammer, Tool.PowerDrill })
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

        tasks[0].Hours = workTimes[0].EndTime.Subtract(workTimes[0].StartTime).TotalHours;

        // Mock DbSet<Task> for Tasks in the DbContext
        var mockTaskSet = new Mock<DbSet<ITDesk.EventClasses.Task>>();
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Provider).Returns(tasks.AsQueryable().Provider);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Expression).Returns(tasks.AsQueryable().Expression);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.ElementType).Returns(tasks.AsQueryable().ElementType);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.GetEnumerator()).Returns(tasks.GetEnumerator());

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
        mockContext.Setup(c => c.Tasks).Returns(mockTaskSet.Object);

        // Act: Calculate the total cost
        double totalCost = @event.TotalCost();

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

        tasks[0].Hours = workTimes[0].EndTime.Subtract(workTimes[0].StartTime).TotalHours;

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
            new CarResource("Car A", 80, 0.086)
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
            new List<string> { resources[0].Id } // Use the resource ID
        );
        rR.RemoteEventId = @event.Id;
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
        double totalCost = @event.TotalCost();

        // Assert: Verify that the total cost matches the expected value
        Assert.AreEqual(188.6, totalCost);
    }

    [TestMethod]
    public void TestToString() {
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
            new ToolKitResource("Kit", new List<Tool> { Tool.Hammer, Tool.PowerDrill })
        };
        Event @event = new Event(
            mockContext.Object,
            "clientId1", 
            "Task1", 
            "Test description", 
            "Completed", 
            "empId1", 
            "1",  // Use the WorkTimeId instead of the WorkTime object
            new List<string> { resources[0].Id }  // Use the resource ID
        );
        resources[0].Events.Add(@event);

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

        var clients = new List<Client>
        {
            new Client("clientId1", "testUser1", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client")
        };

        var employees = new List<Employee>
        {
            new Employee("empId1", "testUser2", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
                new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>())
        };

        var clientData = clients.AsQueryable();
        var employeeData = employees.AsQueryable();

        var mockClientSet = new Mock<DbSet<Client>>();
        mockClientSet.As<IQueryable<Client>>().Setup(m => m.Provider).Returns(clientData.Provider);
        mockClientSet.As<IQueryable<Client>>().Setup(m => m.Expression).Returns(clientData.Expression);
        mockClientSet.As<IQueryable<Client>>().Setup(m => m.ElementType).Returns(clientData.ElementType);
        mockClientSet.As<IQueryable<Client>>().Setup(m => m.GetEnumerator()).Returns(() => clientData.GetEnumerator());
        mockClientSet.Setup(m => m.Add(It.IsAny<Client>())).Callback<Client>(c => clients.Add(c));

        // Mock DbSet<Employee>
        var mockEmployeeSet = new Mock<DbSet<Employee>>();
        mockEmployeeSet.As<IQueryable<Employee>>().Setup(m => m.Provider).Returns(employeeData.Provider);
        mockEmployeeSet.As<IQueryable<Employee>>().Setup(m => m.Expression).Returns(employeeData.Expression);
        mockEmployeeSet.As<IQueryable<Employee>>().Setup(m => m.ElementType).Returns(employeeData.ElementType);
        mockEmployeeSet.As<IQueryable<Employee>>().Setup(m => m.GetEnumerator()).Returns(() => employeeData.GetEnumerator());
        mockEmployeeSet.Setup(m => m.Add(It.IsAny<Employee>())).Callback<Employee>(e => employees.Add(e));

        mockContext.Setup(m => m.Clients).Returns(mockClientSet.Object);
        mockContext.Setup(m => m.Employees).Returns(mockEmployeeSet.Object);

        string expectedOutput = "------ Completed Event ------\n" +
                        "\tId: " + @event.Id + "\n" +
                        "\tDate: 2025/04/01 10:00:00 - 2025/04/01 13:00:00\n" +
                        "\tClient: testUser1, test user (he/him) - Test client\n" +
                        "\tEmployee: testUser2, test user (he/him) - Test employee\n" +
                        "\tTask Type: Setup Task\n" +
                        "\tPayment Type: Hourly\n" +
                        "\tResources: " + resources[0].Id + "\n" +
                        "\tDescription: Test description";

        Assert.AreEqual(expectedOutput, @event.ToString(), "ToString does not match the expected value.");

    }

}
