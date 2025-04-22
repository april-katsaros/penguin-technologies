using ITDesk;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore;
using Moq;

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
        var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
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
            new (mockContext.Object, "Client1", new SetupTask(), "description2", "ToDo"),
            new (mockContext.Object, "ClientC", new SetupTask(), "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", new SetupTask(), "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", new SetupTask(), "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", new SetupTask(), "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee(mockContext.Object, "Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        EventManager em = new EventManager(mockContext.Object);
        Resource tk = new ToolKitResource(mockContext.Object, "The kit" ,new List<Tool>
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
        string id = events[0].Id;
        string tid = tk.Id;
        em.MarkEventAsActive(emp, id, res, wt);
        var e = em.GetSpecificEvent(emp, id);
        string result = $"{e.EmployeeId} {e.ResourceIds[0]} {e.Date}";
        string desired = $"Employee1 {tid} 2025/04/01 09:00:00 - 2025/04/01 13:00:00";
        Assert.AreEqual(desired, result);
    }

    /// <summary>
    /// Tests to make sure we can not assign an event to an employee with a conflicting pre-existing event
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive_ConflictingSchedule()
    {
       var mockSetEvent = new Mock<DbSet<Event>>();
        var mockSetUser = new Mock<DbSet<User>>();
        var mockSetResource = new Mock<DbSet<Resource>>();
        var mockSetWorkTime = new Mock<DbSet<WorkTime>>();
        var mockContext = new Mock<ITDeskContext>();
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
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
            new (mockContext.Object, "Client1", new SetupTask(), "description2", "ToDo"),
            new (mockContext.Object, "ClientC", new SetupTask(), "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", new SetupTask(), "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", new SetupTask(), "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", new SetupTask(), "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee(mockContext.Object, "Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        EventManager em = new EventManager(mockContext.Object);
        Resource tk = new ToolKitResource(mockContext.Object, "The kit" ,new List<Tool>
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

        string id = events[0].Id;
        try
        {
            em.MarkEventAsActive(emp, id, res, wt);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("The given time does not fit in the schedule of the current employee", e.Message);
        }
    }

    /// <summary>
    /// Tests to make sure the desired resources are free at the time
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive_ConflictingSchedule_Resource()
    {
        List<Event> events = new List<Event>
        {
            new ("Client1", new SetupTask(), "description2", "ToDo")
        };
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        }, new List<Review>());
        
        EventManager em = new EventManager(events);
        Resource tk = new ToolKitResource("The kit", new List<WorkTime>
        {
            new (DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T15:00:00"))
        },new List<Tool>());
        
        List<Resource> res = new List<Resource>{tk};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

        string id = events[0].Id;
        try
        {
            em.MarkEventAsActive(emp, id, res, wt);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("The kit does not fit in the schedule", e.Message);
        }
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
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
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
            new (mockContext.Object, "Client1", new SetupTask(), "description2", "ToDo"),
            new (mockContext.Object, "ClientC", new SetupTask(), "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", new SetupTask(), "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", new SetupTask(), "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", new SetupTask(), "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee(mockContext.Object, "Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        EventManager em = new EventManager(mockContext.Object);
        Resource tk = new ToolKitResource(mockContext.Object, "The kit" ,new List<Tool>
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
        string id = events[0].Id;
        em.ChangeEventAsignee(emp, id);
        Assert.AreEqual(emp.Id, em.Events[0].EmployeeId);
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
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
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
            new (mockContext.Object, "Client1", new SetupTask(), "description2", "ToDo"),
            new (mockContext.Object, "ClientC", new SetupTask(), "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", new SetupTask(), "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", new SetupTask(), "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", new SetupTask(), "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee(mockContext.Object, "Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        EventManager em = new EventManager(mockContext.Object);
        Resource tk = new ToolKitResource(mockContext.Object, "The kit" ,new List<Tool>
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
        string id = events[0].Id;
        em.RemoveCurrentEmployeeFromEvent(emp, id);
        Assert.AreEqual(null, em.Events[0].Employee);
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
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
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
            new (mockContext.Object, "Client1", new SetupTask(), "description2", "ToDo"),
            new (mockContext.Object, "ClientC", new SetupTask(), "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", new SetupTask(), "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", new SetupTask(), "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", new SetupTask(), "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee(mockContext.Object, "Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        EventManager em = new EventManager(mockContext.Object);
        Resource tk = new ToolKitResource(mockContext.Object, "The kit" ,new List<Tool>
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
        string id = events[0].Id;
        try
        {
            em.RemoveCurrentEmployeeFromEvent(emp, id);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual($"Event with id {id} was not found or you are not the designated employee.", e.Message);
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
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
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
            new (mockContext.Object, "Client1", new SetupTask(), "description2", "ToDo"),
            new (mockContext.Object, "ClientC", new SetupTask(), "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", new SetupTask(), "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", new SetupTask(), "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", new SetupTask(), "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee(mockContext.Object, "Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        EventManager em = new EventManager(mockContext.Object);
        Resource tk = new ToolKitResource(mockContext.Object, "The kit" ,new List<Tool>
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
        List<Event> newEvents = em.ViewEmployeeEvents("Employee4");
        string result = "";
        string idA = events[4].Id;
        string idB = events[5].Id;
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
        mockContext.Setup(x => x.Events).Returns(mockSetEvent.Object);
        mockContext.Setup(x => x.Users).Returns(mockSetUser.Object);
        mockContext.Setup(x => x.Resources).Returns(mockSetResource.Object);
        mockContext.Setup(x => x.WorkTime).Returns(mockSetWorkTime.Object);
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
        Resource r = new CleaningResource(mockContext.Object, "Clean", new List<ProductInfo>());
        var workTimesQuery = workTimes.AsQueryable();
        List<Event> events = new List<Event>
        {
            new (mockContext.Object, "Client1", new SetupTask(), "description2", "ToDo"),
            new (mockContext.Object, "ClientC", new SetupTask(), "description3", "Completed", "Employee3", workTimes[0].Id, new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new (mockContext.Object, "ClientA", new SetupTask(), "description4", "Completed", "Employee2", workTimes[1].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new (mockContext.Object, "ClientB", new SetupTask(), "description5", "Completed", "Employee4", workTimes[2].Id,  new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new (mockContext.Object, "ClientD", new SetupTask(), "description6", "Completed", "Employee4", workTimes[3].Id, new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        var eventsQuery = events.AsQueryable();
        
        
        User emp = new Employee(mockContext.Object, "Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        EventManager em = new EventManager(mockContext.Object);
        Resource tk = new ToolKitResource(mockContext.Object, "The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        var resourceQuery = new List<Resource>
        {
            tk,
            r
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
        string result = "";
        List<Event> newEvents = em.ViewResourceEvents(emp, r.Id);
        string idA = events[3].Id;
        string idB = events[5].Id;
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
        List<Event> events = new List<Event>
        {
            new ("ClientA", new SetupTask(), "description1", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-06-01T10:00:00"), DateTime.Parse("2025-06-01T13:00:00")), new List<string>()
                {
                    "Toolkit1",
                    "Toolkit2",
                    "CleaningKit1",
                }),
            new ("ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            })
        };
        User admin = new Admin("A1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager");
        EventManager em = new EventManager(events);
        string result = "";
        WorkTime wt = new WorkTime(DateTime.Parse("2025-06-01T10:00:00"), DateTime.Parse("2025-06-01T13:00:00"));
        List<Event> newEvents = em.ViewEventsInDateRange(admin, wt);
        string id = events[0].Id;
        string expected = $"{id}\n";
        foreach (Event e in newEvents)
        {
            result += e.Id + "\n";
        }
        Assert.AreEqual(expected, result);
    }

    /// <summary>
    /// Tests if we can add an event while logged in as a client, should allow
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestAddEvent_Client()
    {
        List<Event> events = new List<Event>
        {
            new ("ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            }),
        };
        Event newEvent = new Event("Client1", new InstallationTask(), "description", "ToDo");
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");
        EventManager em = new EventManager(events);
        em.AddEvent(client, newEvent);
    }

    /// <summary>
    /// Makes sure we can not add events if we have outstanding events
    /// </summary>
    [TestMethod]
    public void TestAddEvent_Client_OutstandingEvents()
    {
        List<Event> events = new List<Event>
        {
            new ("Client1", new SetupTask(), "description2", "ToDo", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Event newEvent = new Event("Client1", new InstallationTask(), "description", "ToDo");
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");
        EventManager em = new EventManager(events);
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
        List<Event> events = new List<Event>
        {
            new ("Client1", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Event newEvent = new Event("Client2", new InstallationTask(), "description", "ToDo");
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Radno");
        EventManager em = new EventManager(events);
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
        List<Event> events = new List<Event>
        {
            new ("ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            }),
        };
        Event newEvent = new Event("Client1", new InstallationTask(), "description", "ToDo");
        User employee = new Employee("Employee1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        EventManager em = new EventManager(events);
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
        Event desired = new("ClientA", new SetupTask(), "description1", "Completed", "Employee1", new WorkTime(
            DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
        {
            "Toolkit1",
            "Toolkit2",
            "CleaningKit1",
        });
        List<Event> events = new List<Event>
        {
            desired,
            new ("ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            }),
        };
        EventManager em = new EventManager(events);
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
        List<Event> events = new List<Event>
        {
            new ("ClientC", new SetupTask(), "description3", "ToDo", "Employee3", new WorkTime(
                DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        EventManager em = new EventManager(events);

        em.UpdateEventStatuses();
        Assert.AreEqual(Status.Overdue, em.Events[0].Status);
    }

    /// <summary>
    /// Test to make sure you can mark an event as completed
    /// </summary>
    [TestMethod]
    public void TestMarkEventAsCompleted()
    {
        List<Event> events = new List<Event>
        {
            new ("ClientC", new SetupTask(), "description3", "InProgress", "Employee2", new WorkTime(
                DateTime.Parse("2025-03-30T10:00:00"), DateTime.Parse("2025-03-30T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        EventManager em = new EventManager(events);
        User emp = new Employee("Employee2", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        string id = events[0].Id;
        em.MarkEventAsCompleted(emp, id);
        Assert.AreEqual(Status.Completed, em.Events[0].Status);
    }
    
    /// <summary>
    /// Test to make sure not any employee can change an event status
    /// </summary>
    [TestMethod]
    public void TestMarkEventAsCompleted_NotSameEmployee()
    {
        List<Event> events = new List<Event>
        {
            new ("ClientC", new SetupTask(), "description3", "InProgress", "Employee2", new WorkTime(
                DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        EventManager em = new EventManager(events);
        User emp = new Employee("Employee3", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager", new List<ITDesk.EventClasses.Task>()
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
        List<Event> events = new List<Event>
        {
            new ("Client1", new SetupTask(), "description2", "Completed"),
            new ("ClientC", new SetupTask(), "description3", "InProgress", "Employee2", new WorkTime(
                DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        User admin = new Client("Client1", "Guy", "Dude", "Boy", "he", new DateTime(1999, 1, 1), "Manager");
        EventManager em = new EventManager(events);
        Event ev = new Event(events[0]);
        try
        {
            em.AddEvent(admin, ev);
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("You cannot add an event when the event has already been added", e.Message);
        }
    }
}
