using ITDesk;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore;
using Moq;
using Task = ITDesk.EventClasses.Task;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This test class is used to test the various functionalities of the event manager
/// </summary>
[TestClass]
public class EventManagerTest
{
    /// <summary>
    /// Tests if we are able to assign an employee to a specific event when they do not have conflicting events
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive()
    {
        // Arrange
        var mockSetTask = new Mock<DbSet<ITDesk.EventClasses.Task>>();
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();

        // Setup Tasks
        Task installationTask = new InstallationTask();
        installationTask.Id = "InstallationTask1";
        Task installationTaskE1 = new InstallationTask();
        installationTaskE1.Id = "InstallationTaskE1";

        List<Task> tasks = new List<Task>() { installationTask, installationTaskE1 };

        // Set the correct WorkTime for employee
        WorkTime wt = new WorkTime(DateTime.Parse("2025-10-01T10:00:00"), DateTime.Parse("2025-10-01T13:00:00")); // Use 2025-04-01 to match employee schedule
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            wt //Needed here for event to be added later
        };
        

        // Setup Events
        List<Event> events = new List<Event>
        {
            new Event(mockContext.Object, "Client1", "InstallationTaskE1", "description1", "ToDo"),
            new Event(mockContext.Object, "ClientC", "InstallationTask2", "description2", "Completed", "Employee3", workTimes[0].Id, new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }),
            new Event(mockContext.Object, "ClientA", "InstallationTask3", "description3", "Completed", "Employee2", workTimes[1].Id, new List<string> { "Toolkit1", "Toolkit2", "CleaningKit2" }),
            new Event(mockContext.Object, "ClientB", "InstallationTask4", "description4", "Completed", "Employee4", workTimes[2].Id, new List<string> { "Toolkit1", "Toolkit2", "Car1" }),
            new Event(mockContext.Object, "ClientD", "InstallationTask5", "description5", "Completed", "Employee4", workTimes[3].Id, new List<string> { "Toolkit1", "Toolkit3", "CleaningKit2" })
        };
        var eventsQuery = events.AsQueryable();

        // Setup Employee
        Employee usr = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", 
                                new List<Task>() { installationTask }, 
                                 new List<WorkTime>(), 
                                new List<Review>());
        var shift = new WorkTime(DateTime.Parse("2025-10-01T09:00:00"), DateTime.Parse("2025-10-01T17:00:00")); // employee
        shift.Employees.Add(usr); // simulate bridge table
        workTimes.Add(shift);
        usr.WorkingHours.Add(shift);
        var workTimesQuery = workTimes.AsQueryable();
        var UsersQuery = new List<User> { usr }.AsQueryable();

        installationTask.Employees.Add(usr);
        var taskQuery = tasks.AsQueryable();

        // Setup Resource
        Resource tk = new ToolKitResource("The kit", new List<Tool> { Tool.Hammer, Tool.PowerDrill });
        var resourceQuery = new List<Resource> { tk }.AsQueryable();

        // Prepare the resources to be assigned
        List<string> res = new List<string> { tk.Id };

        // Mock DbSet behavior for context and entities
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());

        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());

        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());

        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());

        mockSetTask.As<IQueryable<Task>>().Setup(x => x.Provider).Returns(taskQuery.Provider);
        mockSetTask.As<IQueryable<Task>>().Setup(x => x.Expression).Returns(taskQuery.Expression);
        mockSetTask.As<IQueryable<Task>>().Setup(x => x.ElementType).Returns(taskQuery.ElementType);
        mockSetTask.As<IQueryable<Task>>().Setup(x => x.GetEnumerator()).Returns(taskQuery.GetEnumerator());

        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        mockContext.Setup(x => x.Tasks).Returns(mockSetTask.Object);
        Assert.AreEqual(1, usr.WorkingHours.Count);
        var em = new EventManager(mockContext.Object);
        // Act
        string eventId = events[0].Id;
        em.MarkEventAsActive(usr, eventId, res, wt);
        

        // Get the specific event after activation
        var e = em.GetSpecificEvent(usr, eventId);
        
        // Assert
        string result = $"{e.EmployeeId} {e.ResourceIds[0]} {e.Date}";
        string expected = $"Employee1 {tk.Id} 2025/10/01 10:00:00 - 2025/10/01 13:00:00";
        Assert.AreEqual(expected, result);
    }

    /// <summary>
    /// Tests to make sure we can not assign an event to an employee with a conflicting pre-existing event
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive_ConflictingSchedule()
    {
        // Arrange
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();

        // Set the correct WorkTime for employee
        WorkTime wt = new WorkTime(DateTime.Parse("2025-10-01T10:00:00"), DateTime.Parse("2025-10-01T13:00:00")); // Use 2025-04-01 to match employee schedule
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            wt //Needed here for event to be added later
        };
        

        // Setup Events
        List<Event> events = new List<Event>
        {
            new Event(mockContext.Object, "Client1", "SetupTask1", "description1", "ToDo"),
            new Event(mockContext.Object, "ClientC", "SetupTask2", "description2", "Completed", "Employee3", workTimes[0].Id, new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }),
            new Event(mockContext.Object, "ClientA", "SetupTask3", "description3", "Completed", "Employee2", workTimes[1].Id, new List<string> { "Toolkit1", "Toolkit2", "CleaningKit2" }),
            new Event(mockContext.Object, "ClientB", "SetupTask4", "description4", "Completed", "Employee4", workTimes[2].Id, new List<string> { "Toolkit1", "Toolkit2", "Car1" }),
            new Event(mockContext.Object, "ClientD", "SetupTask5", "description5", "Completed", "Employee4", workTimes[3].Id, new List<string> { "Toolkit1", "Toolkit3", "CleaningKit2" })
        };
        var eventsQuery = events.AsQueryable();

        // Setup Employee
        Employee usr = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", 
                                new List<ITDesk.EventClasses.Task> { new InstallationTask() }, 
                                 new List<WorkTime>(), 
                                new List<Review>());
        var shift = new WorkTime(DateTime.Parse("2025-11-01T09:00:00"), DateTime.Parse("2025-11-01T17:00:00")); // employee
        shift.Employees.Add(usr); // simulate bridge table
        workTimes.Add(shift);
        usr.WorkingHours.Add(shift);
        var workTimesQuery = workTimes.AsQueryable();
        var UsersQuery = new List<User> { usr }.AsQueryable();

        // Setup Resource
        Resource tk = new ToolKitResource("The kit", new List<Tool> { Tool.Hammer, Tool.PowerDrill });
        var resourceQuery = new List<Resource> { tk }.AsQueryable();

        // Prepare the resources to be assigned
        List<string> res = new List<string> { tk.Id };

        // Mock DbSet behavior for context and entities
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());

        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());

        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());

        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());

        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        Assert.AreEqual(1, usr.WorkingHours.Count);
        var em = new EventManager(mockContext.Object);
        // Act
        string eventId = events[0].Id;
        try
        {
            em.MarkEventAsActive(usr, eventId, res, wt);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual($"The given time does not fit in the schedule of {usr.Username}, {wt}", e.Message);
        }
    }

    /// <summary>
    /// Tests to make sure the desired resources are free at the time
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive_ConflictingSchedule_Resource()
    {
       // Arrange
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();

        // Set the correct WorkTime for employee
        WorkTime wt = new WorkTime(DateTime.Parse("2025-10-01T10:00:00"), DateTime.Parse("2025-10-01T13:00:00")); // Use 2025-04-01 to match employee schedule
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            wt //Needed here for event to be added later
        };
        

        // Setup Events
        List<Event> events = new List<Event>
        {
            new Event(mockContext.Object, "Client1", "SetupTask1", "description1", "ToDo"),
            new Event(mockContext.Object, "ClientC", "SetupTask2", "description2", "Completed", "Employee3", workTimes[0].Id, new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }),
            new Event(mockContext.Object, "ClientA", "SetupTask3", "description3", "Completed", "Employee2", workTimes[1].Id, new List<string> { "Toolkit1", "Toolkit2", "CleaningKit2" }),
            new Event(mockContext.Object, "ClientB", "SetupTask4", "description4", "Completed", "Employee4", workTimes[2].Id, new List<string> { "Toolkit1", "Toolkit2", "Car1" }),
            new Event(mockContext.Object, "ClientD", "SetupTask5", "description5", "Completed", "Employee4", workTimes[3].Id, new List<string> { "Toolkit1", "Toolkit3", "CleaningKit2" })
        };
        var eventsQuery = events.AsQueryable();

        // Setup Employee
        Employee usr = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", 
                                new List<ITDesk.EventClasses.Task> { new InstallationTask() }, 
                                 new List<WorkTime>(), 
                                new List<Review>());
        var shift = new WorkTime(DateTime.Parse("2025-10-01T09:00:00"), DateTime.Parse("2025-10-01T17:00:00")); // employee
        shift.Employees.Add(usr); // simulate bridge table
        workTimes.Add(shift);
        usr.WorkingHours.Add(shift);
        var workTimesQuery = workTimes.AsQueryable();
        var UsersQuery = new List<User> { usr }.AsQueryable();

        // Setup Resource
        Resource tk = new ToolKitResource("The kit", new List<Tool> { Tool.Hammer, Tool.PowerDrill });
        Resource cl = new CleaningResource("The kit", new List<ProductInfo>());
        var conshift = new WorkTime(DateTime.Parse("2025-10-01T11:00:00"), DateTime.Parse("2025-10-01T12:00:00"));
        conshift.Resources.Add(tk);
        workTimes.Add(conshift);
        tk.WorkTimes.Add(conshift);
        var resourceQuery = new List<Resource> { tk }.AsQueryable();

        // Prepare the resources to be assigned
        List<string> res = new List<string> { cl.Id ,tk.Id };

        // Mock DbSet behavior for context and entities
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());

        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());

        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());

        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());

        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        Assert.AreEqual(1, usr.WorkingHours.Count);
        var em = new EventManager(mockContext.Object);
        // Act
        string eventId = events[0].Id;
        try
        {
            em.MarkEventAsActive(usr, eventId, res, wt);
            Assert.Fail();
        }
        catch (Exception e)
        { }
    }

    /// <summary>
    /// Tests if we can change the assignee of an event to a different employee
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestChangeEventAsignee()
    {
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();
        
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        };
        var workTimesQuery = workTimes.AsQueryable();
        List<Event> events = new List<Event>
        {
            new (mockContext.Object, "Client1", "new SetupTask()1", "description2", "ToDo"),
            new (mockContext.Object, "ClientC", "new SetupTask()2", "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", "new SetupTask()3", "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", "new SetupTask()4", "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", "new SetupTask()5", "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        events[1].EmployeeId = null;
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee("Employee2", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            workTimes[4]
        }, new List<Review>());
        
        var UsersQuery = new List<User>
        {
            emp
        }.AsQueryable();
        Resource tk = new ToolKitResource("The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        var resourceQuery = new List<Resource>
        {
            tk
        }.AsQueryable();
        List<string> res = new List<string>{tk.Id};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());
        mockSetEvent.Setup(m => m.Find(It.IsAny<object[]>())).Returns<object[]>(ids => events.FirstOrDefault(e => e.Id == (string)ids[0]));
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        EventManager em = new EventManager(mockContext.Object);
        string id = events[1].Id;
        em.ChangeEventAsignee(emp, id);
        var admin = new Admin("A1", "AdminGuy", "Guy", "Dude", "he/him", new DateTime(1999,1,1), null);
        var @event = em.GetSpecificEvent(admin, id);
        Assert.AreEqual(emp.Id, @event.EmployeeId);
    }

    /// <summary>
    /// Tests if we can remove an employee from a specific event
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestRemoveCurrentEmployeeFromEvent()
    {
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();
        
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        };
        var workTimesQuery = workTimes.AsQueryable();
        List<Event> events = new List<Event>
        {
            new (mockContext.Object, "Client1", "new SetupTask()1", "description2", "ToDo"),
            new (mockContext.Object, "ClientC", "new SetupTask()2", "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", "new SetupTask()3", "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", "new SetupTask()4", "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", "new SetupTask()5", "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee("Employee3", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            workTimes[4]
        }, new List<Review>());
        var UsersQuery = new List<User>
        {
            emp
        }.AsQueryable();
        Resource tk = new ToolKitResource("The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        var resourceQuery = new List<Resource>
        {
            tk
        }.AsQueryable();
        List<string> res = new List<string>{tk.Id};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        string id = events[1].Id;
        var admin = new Admin("A1","AdminGuy", "Guy", "Dude", "he/him", new DateTime(1999,1,1),"Manager");

        EventManager em = new EventManager(mockContext.Object);
        
        em.RemoveCurrentEmployeeFromEvent(emp, id);
        var @event = em.GetSpecificEvent(admin, id);
        Assert.AreEqual(null, @event.EmployeeId);
        em.RemoveCurrentEmployeeFromEvent(admin, events[2].Id);
        var @event2 = em.GetSpecificEvent(admin, events[2].Id);
        Assert.AreEqual(null, @event2.EmployeeId);
    }

    /// <summary>
    /// Tests to make sure we can not remove an assigned employee if we are not that employee
    /// </summary>
    [TestMethod]
    public void TestRemoveCurrentEmployeeFromEvent_NotSameEmployee()
    {
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();
        
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        };
        var workTimesQuery = workTimes.AsQueryable();
        List<Event> events = new List<Event>
        {
            new (mockContext.Object, "Client1", "new SetupTask()1", "description2", "ToDo"),
            new (mockContext.Object, "ClientC", "new SetupTask()2", "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", "new SetupTask()3", "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", "new SetupTask()4", "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", "new SetupTask()5", "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            workTimes[4]
        }, new List<Review>());
        var UsersQuery = new List<User>
        {
            emp
        }.AsQueryable();
        Resource tk = new ToolKitResource("The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        var resourceQuery = new List<Resource>
        {
            tk
        }.AsQueryable();
        List<string> res = new List<string>{tk.Id};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        EventManager em = new EventManager(mockContext.Object);
        string id = events[1].Id;
        try
        {
            em.RemoveCurrentEmployeeFromEvent(emp, id);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual($"You are not the designated employee of this event {emp.Id}.", e.Message);
        }
    }
    
    /// <summary>
    /// Tests if we can view all the events that a specific employee is assigned to
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestViewEmployeeEvents()
    {
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();
        
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        };
        var workTimesQuery = workTimes.AsQueryable();
        List<Event> events = new List<Event>
        {
            new (mockContext.Object, "Client1", "new SetupTask()1", "description2", "ToDo"),
            new (mockContext.Object, "ClientC", "new SetupTask()2", "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", "new SetupTask()3", "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", "new SetupTask()4", "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", "new SetupTask()5", "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            workTimes[4]
        }, new List<Review>());
        var UsersQuery = new List<User>
        {
            emp
        }.AsQueryable();
        Resource tk = new ToolKitResource("The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        var resourceQuery = new List<Resource>
        {
            tk
        }.AsQueryable();
        List<string> res = new List<string>{tk.Id};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        EventManager em = new EventManager(mockContext.Object);
        List<Event> newEvents = em.ViewUserEvents("Employee4");
        string result = "";
        string idA = events[3].Id;
        string idB = events[4].Id;
        string expected = $"{idA}\n{idB}\n";
        foreach (Event e in newEvents)
        {
            result += e.Id + "\n";
        }
        Assert.AreEqual(expected, result);
    }

    /// <summary>
    /// Tests if we can view all events that require a specific type of resource
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestViewResourceEvents()
    {
        
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();
        
        List<WorkTime> workTimes = new List<WorkTime>
        {
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(
                DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        };
        Resource r = new CleaningResource("Clean", new List<ProductInfo>());
        Resource tk = new ToolKitResource("The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        string id = r.Id;
        var workTimesQuery = workTimes.AsQueryable();
        List<Event> events = new List<Event>
        {
            new (mockContext.Object, "Client1", "new", "description1", "ToDo"),
            new (mockContext.Object, "ClientC", "new1", "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", "new SetupTask()3", "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", "new SetupTask()4", "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                id
            }),
            new (mockContext.Object, "ClientD", "new SetupTask()5", "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                id
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            workTimes[4]
        }, new List<Review>());
        var UsersQuery = new List<User>
        {
            emp
        }.AsQueryable();
        r.Events.Add(events[3]);
        r.Events.Add(events[4]);
        var resourceQuery = new List<Resource>
        {
            tk,
            r
        }.AsQueryable();
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Provider).Returns(resourceQuery.Provider);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.Expression).Returns(resourceQuery.Expression);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.ElementType).Returns(resourceQuery.ElementType);
        mockSetResource.As<IQueryable<Resource>>().Setup(x => x.GetEnumerator()).Returns(resourceQuery.GetEnumerator());
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Provider).Returns(eventsQuery.Provider);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.Expression).Returns(eventsQuery.Expression);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.ElementType).Returns(eventsQuery.ElementType);
        mockSetEvent.As<IQueryable<Event>>().Setup(x => x.GetEnumerator()).Returns(eventsQuery.GetEnumerator());
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Provider).Returns(workTimesQuery.Provider);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.Expression).Returns(workTimesQuery.Expression);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.ElementType).Returns(workTimesQuery.ElementType);
        mockSetWorkTime.As<IQueryable<WorkTime>>().Setup(x => x.GetEnumerator()).Returns(workTimesQuery.GetEnumerator());
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Provider).Returns(UsersQuery.Provider);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.Expression).Returns(UsersQuery.Expression);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.ElementType).Returns(UsersQuery.ElementType);
        mockSetUser.As<IQueryable<User>>().Setup(x => x.GetEnumerator()).Returns(UsersQuery.GetEnumerator());

        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        
        string result = "";
        EventManager em = new EventManager(mockContext.Object);
        List<Event> newEvents = em.ViewResourceEvents(emp, "Cleaning Resource");
        string idA = events[3].Id;
        string idB = events[4].Id;
        string expected = $"{idA}\n{idB}\n";
        foreach (Event e in newEvents)
        {
            result += e.Id + "\n";
        }
        Assert.AreEqual(expected, result);
    }

    /// <summary>
    /// Tests if we can see all events that are held on a specific day (Month and weekday)
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestViewEventsAtTime()
    {
        // Arrange: Mock DbContext and necessary sets (Events, WorkTimes)
        var mockContext = new Mock<ITDeskContext>();

        // Mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-06-01T10:00:00"), DateTime.Parse("2025-06-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";
        workTimes[1].Id = "2";
        workTimes[2].Id = "3";

        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(c => c.WorkTime).Returns(mockWorkTimeSet.Object);

        // Mock Admin user
        var admin = new Admin("A1","AdminGuy", "Guy", "Dude", "he/him", new DateTime(1999,1,1),"Manager");

        // Mock Event data referencing workTimes and taskId, using taskId as the task is stored in the database
        var eventList = new List<Event>
        {
            new Event(mockContext.Object, "ClientA", "Task1", "description1", "Completed", "Employee1", "1", new List<string> { "Toolkit1", "Toolkit2", "CleaningKit1" }),
            new Event(mockContext.Object, "ClientA", "Task2", "description2", "Completed", "Employee1", "2", new List<string> { "Toolkit1", "Toolkit2", "CleaningKit3" }),
            new Event(mockContext.Object, "ClientC", "Task2", "description3", "Completed", "Employee3", "3", new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" })
        };

        // Mock the DbSet for Events (without needing to mock TaskDbSet)
        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventList.AsQueryable().Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventList.AsQueryable().Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventList.AsQueryable().ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(eventList.GetEnumerator());

        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);

        // Act: Call ViewEventsInDateRange to retrieve events for June 1st, 2025
        string result = "";
        var eventFilterTime = new WorkTime(DateTime.Parse("2025-06-01T10:00:00"), DateTime.Parse("2025-06-01T13:00:00"));
        List<Event> newEvents = new EventManager(mockContext.Object).ViewEventsInDateRange(admin, eventFilterTime);

        // Prepare the expected result for assertion
        string expected = $"{eventList[0].Id}\n"; // The expected event ID based on the test data
        foreach (var e in newEvents)
        {
            result += e.Id + "\n";
        }

        // Assert: Verify that the expected event IDs are returned for the given date range
        Assert.AreEqual(expected, result);
    }

    /// <summary>
    /// Tests if we can add an event while logged in as a client, should allow
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestAddEvent_Client()
    {
        // Arrange
        var mockContext = new Mock<ITDeskContext>();


        // Mock DbSet<Event>
        var mockEventDbSet = new Mock<DbSet<Event>>();
        var eventList = new List<Event>().AsQueryable();

        var resourceList = new List<Resource>().AsQueryable();
        var mockResourceDbSet = new Mock<DbSet<Resource>>();

        mockResourceDbSet.As<IQueryable<Resource>>().Setup(m => m.Provider).Returns(resourceList.Provider);
        mockResourceDbSet.As<IQueryable<Resource>>().Setup(m => m.Expression).Returns(resourceList.Expression);
        mockResourceDbSet.As<IQueryable<Resource>>().Setup(m => m.ElementType).Returns(resourceList.ElementType);
        mockResourceDbSet.As<IQueryable<Resource>>().Setup(m => m.GetEnumerator()).Returns(resourceList.GetEnumerator()); 
        mockEventDbSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventList.Provider);
        mockEventDbSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventList.Expression);
        mockEventDbSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventList.ElementType);
        mockEventDbSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(eventList.GetEnumerator());

        mockContext.Setup(c => c.Events).Returns(mockEventDbSet.Object);
        mockContext.Setup(c => c.Resources).Returns(mockResourceDbSet.Object);

        // Mock DbSet<Client>
        var clients = new List<Client>
        {
            new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno")
        }.AsQueryable();

        var mockClientDbSet = new Mock<DbSet<Client>>();
        mockClientDbSet.As<IQueryable<Client>>().Setup(m => m.Provider).Returns(clients.Provider);
        mockClientDbSet.As<IQueryable<Client>>().Setup(m => m.Expression).Returns(clients.Expression);
        mockClientDbSet.As<IQueryable<Client>>().Setup(m => m.ElementType).Returns(clients.ElementType);
        mockClientDbSet.As<IQueryable<Client>>().Setup(m => m.GetEnumerator()).Returns(clients.GetEnumerator());

        mockContext.Setup(c => c.Clients).Returns(mockClientDbSet.Object);

        // Mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-06-01T10:00:00"), DateTime.Parse("2025-06-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")),
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";
        workTimes[1].Id = "2";
        workTimes[2].Id = "3";
    
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        // Mock DbSet<Employee>
        var employees1 = new List<Employee>
        {
            new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno", , new List<WorkTime>(), new List<Review>());
        };
        var employees = new List<Employee>().AsQueryable();
        workTimes[0].Employees.Add(employees1[0]);
        var mockEmployeeDbSet = new Mock<DbSet<Employee>>();
        mockEmployeeDbSet.As<IQueryable<Employee>>().Setup(m => m.Provider).Returns(employees.Provider);
        mockEmployeeDbSet.As<IQueryable<Employee>>().Setup(m => m.Expression).Returns(employees.Expression);
        mockEmployeeDbSet.As<IQueryable<Employee>>().Setup(m => m.ElementType).Returns(employees.ElementType);
        mockEmployeeDbSet.As<IQueryable<Employee>>().Setup(m => m.GetEnumerator()).Returns(employees.GetEnumerator());

        mockContext.Setup(c => c.Employees).Returns(mockEmployeeDbSet.Object);

        var workTimes = new List<WorkTime>().AsQueryable();
        var mockWorkTimeDbSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeDbSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.Provider);
        mockWorkTimeDbSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.Expression);
        mockWorkTimeDbSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.ElementType);
        mockWorkTimeDbSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(wt => wt.WorkTime).Returns(mockWorkTimeDbSet.Object);

        // Creating a client and new event
        var client = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");
        var newEvent = new Event(mockContext.Object, "Client1", "taskid", "description", "ToDo");

        var eventManager = new EventManager(mockContext.Object);

        // Act
        eventManager.AddEvent(client, newEvent);

        // Assert
        mockEventDbSet.Verify(m => m.Add(It.IsAny<Event>()), Times.Once());
        mockContext.Verify(c => c.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Makes sure we can not add events if we have outstanding events
    /// </summary>
    [TestMethod]
    public void TestAddEvent_Client_OutstandingEvents()
    {
        // Arrange
        var mockContext = new Mock<ITDeskContext>();

        // Create events and seed Event DbSet
        var existingEvent = new Event(mockContext.Object, "Client1", "t001", "description2", "ToDo", "Employee1", "workTime1.Id", new List<string>
        {
            "Toolkit1", "Toolkit2", "CleaningKit3"
        });

        var eventList = new List<Event> { existingEvent }.AsQueryable();

        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventList.Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventList.Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventList.ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(eventList.GetEnumerator());
        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);

        // Create new event
        var newEvent = new Event(mockContext.Object, "Client1", "t002", "description", "ToDo");

        // Create client
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");

        // Act & Assert
        var em = new EventManager(mockContext.Object);
        try
        {
            em.AddEvent(client, newEvent);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("You cannot add an event when the client has outstanding events", e.Message);
        }
    }

    /// <summary>
    /// Makes sure we can not add event if we are not the same client
    /// </summary>
    [TestMethod]
    public void TestAddEvent_Client_NotSameClient()
    {
        // Arrange
        var mockContext = new Mock<ITDeskContext>();

        // Create events and seed Event DbSet
        var existingEvent = new Event(mockContext.Object, "Client1", "t001", "description2", "ToDo", "Employee1", "workTime1.Id", new List<string>
        {
            "Toolkit1", "Toolkit2", "CleaningKit3"
        });

        var eventList = new List<Event> { existingEvent }.AsQueryable();

        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventList.Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventList.Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventList.ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(eventList.GetEnumerator());
        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);

        // Create new event
        var newEvent = new Event(mockContext.Object, "Client1", "t002", "description", "ToDo");

        // Create client
        User client = new Client("Client2", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");

        // Act & Assert
        var em = new EventManager(mockContext.Object);
        try
        {
            em.AddEvent(client, newEvent);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("You are not the same client as the event", e.Message);
        }
    }

    /// <summary>
    /// Tests to make sure we can not add an event if we are an employee
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestAddEvent_NotClient()
    {
        // Arrange
        var mockContext = new Mock<ITDeskContext>();

        // Create events and seed Event DbSet
        var existingEvent = new Event(mockContext.Object, "Client1", "t001", "description2", "ToDo", "Employee1", "workTime1.Id", new List<string>
        {
            "Toolkit1", "Toolkit2", "CleaningKit3"
        });

        var eventList = new List<Event> { existingEvent }.AsQueryable();

        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventList.Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventList.Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventList.ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(eventList.GetEnumerator());
        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);

        // Create new event
        var newEvent = new Event(mockContext.Object, "Client1", "t002", "description", "ToDo");

        // Create client
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");

        // Act & Assert
        var em = new EventManager(mockContext.Object);
        User employee = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        try
        {
            em.AddEvent(employee, newEvent);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("You must be a client to add an event", e.Message);
        }
    }

    /// <summary>
    /// Tests if we can retrieve a specific event from its event id
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestGetSpecificEvent()
    {
        // Arrange
        var mockContext = new Mock<ITDeskContext>();

        // Create events and seed Event DbSet
        var desired = new Event(mockContext.Object, "Client1", "t001", "description2", "ToDo", "Employee1", "workTime1.Id", new List<string>
        {
            "Toolkit1", "Toolkit2", "CleaningKit3"
        });

        var eventList = new List<Event> { desired }.AsQueryable();

        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventList.Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventList.Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventList.ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(eventList.GetEnumerator());
        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);

        // Create new event
        var newEvent = new Event(mockContext.Object, "Client1", "t002", "description", "ToDo");

        // Create client
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");

        // Act & Assert
        var em = new EventManager(mockContext.Object);
        User admin = new Admin("A1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager");
        Event result = em.GetSpecificEvent(admin, desired.Id);
        Assert.AreEqual(desired, result);
    }

    /// <summary>
    /// Test to see if an event that has passed for more than a day is set as overdue
    /// </summary>
    [TestMethod]
    public void TestUpdateEventStatuses()
    {
        // Arrange: Set up mock DbContext and EventManager
        var mockContext = new Mock<ITDeskContext>();

        // Create mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")),
            new WorkTime(DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";
        workTimes[1].Id = "2";

        // Mock DbSet<WorkTime> for WorkTimes in the DbContext
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(c => c.WorkTime).Returns(mockWorkTimeSet.Object);

        // Create mock data for Events using WorkTimeIds instead of WorkTime objects
        var events = new List<Event>
        {
            new Event(mockContext.Object, "ClientC", "new SetupTask()", "description3", "ToDo", "Employee3", "1",new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }),
            new Event(mockContext.Object, "ClientA", "new SetupTask()1", "description4", "Completed", "Employee2", "2",new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" })
        };

        // Mock DbSet<Event> for Events in the DbContext
        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(events.AsQueryable().Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(events.AsQueryable().Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(events.AsQueryable().ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(events.GetEnumerator());

        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);
        
        User admin = new Admin("A1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager");

        // Create EventManager with mocked context
        var eventManager = new EventManager(mockContext.Object);

        // Act: Call UpdateEventStatuses to update event statuses
        eventManager.UpdateEventStatuses();

        // Assert: Verify that the status of the first event has been updated
        
        Assert.AreEqual(Status.Overdue, eventManager.GetSpecificEvent(admin, events[0].Id).Status);
        Assert.AreEqual(Status.Completed, eventManager.GetSpecificEvent(admin, events[1].Id).Status);
    }

    /// <summary>
    /// Test to make sure you can mark an event as completed
    /// </summary>
    [TestMethod]
    public void TestMarkEventAsCompleted()
    {
        // Arrange: Set up mock DbContext and EventManager
        var mockContext = new Mock<ITDeskContext>();

        // Create mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")),
            new WorkTime(DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";
        workTimes[1].Id = "2";

        // Mock DbSet<WorkTime> for WorkTimes in the DbContext
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(c => c.WorkTime).Returns(mockWorkTimeSet.Object);

        // Create mock data for Events using WorkTimeIds instead of WorkTime objects
        var events = new List<Event>
        {
            new Event(mockContext.Object, "ClientC", "new SetupTask()", "description3", "ToDo", "Employee3", "1",new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }),
            new Event(mockContext.Object, "ClientA", "new SetupTask()1", "description4", "ToDo", "Employee2", "2",new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" })
        };

        // Mock DbSet<Event> for Events in the DbContext
        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(events.AsQueryable().Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(events.AsQueryable().Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(events.AsQueryable().ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(events.GetEnumerator());

        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);
        var em = new EventManager(mockContext.Object);
        User emp = new Employee("Employee2", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        string id = events[0].Id;
        User admin = new Admin("A1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager");
        em.MarkEventAsCompleted(admin, id);
        Assert.AreEqual(Status.Completed, em.GetSpecificEvent(admin, events[0].Id).Status);
        em.MarkEventAsCompleted(admin, events[1].Id);
        Assert.AreEqual(Status.Completed, em.GetSpecificEvent(admin, events[1].Id).Status);
    }
    
    /// <summary>
    /// Test to make sure not any employee can change an event status
    /// </summary>
    [TestMethod]
    public void TestMarkEventAsCompleted_NotSameEmployee()
    {
        // Arrange: Set up mock DbContext and EventManager
        var mockContext = new Mock<ITDeskContext>();

        // Create mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")),
            new WorkTime(DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";
        workTimes[1].Id = "2";

        // Mock DbSet<WorkTime> for WorkTimes in the DbContext
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(c => c.WorkTime).Returns(mockWorkTimeSet.Object);

        // Create mock data for Events using WorkTimeIds instead of WorkTime objects
        var events = new List<Event>
        {
            new Event(mockContext.Object, "ClientC", "new SetupTask()", "description3", "ToDo", "Employee3", "1",new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }),
            new Event(mockContext.Object, "ClientA", "new SetupTask()1", "description4", "Completed", "Employee2", "2",new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" })
        };

        // Mock DbSet<Event> for Events in the DbContext
        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(events.AsQueryable().Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(events.AsQueryable().Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(events.AsQueryable().ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(events.GetEnumerator());

        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);
        var em = new EventManager(mockContext.Object);
        User emp = new Employee("Employee6", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        string id = events[0].Id;
        try
        {
            em.MarkEventAsCompleted(emp, id);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("You must be the same employee as the event, an admin to change its status, or the event must be in progress.", e.Message);
        }
    }

    [TestMethod]
    public void TestAddEvent_Preexisting()
    {
        // Arrange: Set up mock DbContext and EventManager
        var mockContext = new Mock<ITDeskContext>();

        // Create mock WorkTime data
        var workTimes = new List<WorkTime>
        {
            new WorkTime(DateTime.Parse("2025-03-01T10:00:00"),DateTime.Parse("2025-03-01T13:00:00")),
            new WorkTime(DateTime.Parse("2027-04-01T10:00:00"),DateTime.Parse("2027-04-01T13:00:00"))
        };
        workTimes[0].Id = "1";
        workTimes[1].Id = "2";

        // Mock DbSet<WorkTime> for WorkTimes in the DbContext
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimes.AsQueryable().Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimes.AsQueryable().Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimes.AsQueryable().ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(workTimes.GetEnumerator());

        mockContext.Setup(c => c.WorkTime).Returns(mockWorkTimeSet.Object);

        // Create mock data for Events using WorkTimeIds instead of WorkTime objects
        var events = new List<Event>
        {
            new Event 
            { 
                ClientId = "ClientC", 
                TaskId = "new SetupTask()", 
                Description = "description3", 
                Status = Status.ToDo, 
                EmployeeId = "Employee3", 
                WorkTimeId = "1",  // Use the WorkTimeId instead of WorkTime object
                ResourceIds = new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }
            },
            new Event 
            { 
                ClientId = "ClientA", 
                TaskId = "new SetupTask()1", 
                Description = "description4", 
                Status = Status.Completed, 
                EmployeeId = "Employee2", 
                WorkTimeId = "2",  // Use the WorkTimeId instead of WorkTime object
                ResourceIds = new List<string> { "Toolkit3", "Toolkit2", "CleaningKit1" }
            }
        };

        // Mock DbSet<Event> for Events in the DbContext
        var mockEventSet = new Mock<DbSet<Event>>();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(events.AsQueryable().Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(events.AsQueryable().Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(events.AsQueryable().ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(events.GetEnumerator());

        mockContext.Setup(c => c.Events).Returns(mockEventSet.Object);
        var em = new EventManager(mockContext.Object);
        User client = new Client("ClientC", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager");
        Event ev = new Event(events[0]);
        try
        {
            em.AddEvent(client, ev);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("You cannot add an event when the event has already been added", e.Message);
        }
    }
}
