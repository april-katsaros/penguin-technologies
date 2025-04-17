using ITDesk;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This test class is used to test the various functionalities of the event manager
/// </summary>
[TestClass]
public class EventManagerTest
{
    /// <summary>
    /// Tests if we can successfully load the events that are in the database
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestLoadEventsFromDB(){}

    /// <summary>
    /// Tests if we are able to assign an employee to a specific event when they do not have conflicting events
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive()
    {
        List<Event> events = new List<Event>
        {
            new ("E2", "Client1", new SetupTask(), "description2", "ToDo"),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        }, new List<Review>());
        EventManager em = new EventManager(events);
        Resource tk = new ToolKitResource("Toolkit1", "The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        List<Resource> res = new List<Resource>{tk};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));
        
        em.MarkEventAsActive(emp, "E2", res, wt);
        string result = $"{em.Events[0].EmployeeId} {em.Events[0].ResourceIds[0]} {em.Events[0].Date}";
        string desired = "Employee1 Toolkit1 2025-04-01 09:00:00 - 2025-04-01 13:00:00";
        Assert.AreEqual(desired, result);
    }

    /// <summary>
    /// Tests to make sure we can not assign an event to an employee with a conflicting pre-existing event
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive_ConflictingSchedule()
    {
        List<Event> events = new List<Event>
        {
            new ("E2", "Client1", new SetupTask(), "description2", "ToDo"),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "ToDo", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T12:00:00"), DateTime.Parse("2025-04-01T15:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        }, new List<Review>());
        EventManager em = new EventManager(events);
        Resource tk = new ToolKitResource("Toolkit1", "The kit" ,new List<Tool>
        {
            Tool.Hammer,
            Tool.PowerDrill
        });
        List<Resource> res = new List<Resource>{tk};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

        try
        {
            em.MarkEventAsActive(emp, "E2", res, wt);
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
            new ("E2", "Client1", new SetupTask(), "description2", "ToDo")
        };
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T08:00:00"), DateTime.Parse("2025-04-01T17:00:00"))
        }, new List<Review>());
        
        EventManager em = new EventManager(events);
        Resource tk = new ToolKitResource("Toolkit1", "The kit", new List<WorkTime>
        {
            new (DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T15:00:00"))
        },new List<Tool>());
        
        List<Resource> res = new List<Resource>{tk};
        WorkTime wt = new WorkTime(DateTime.Parse("2025-04-01T09:00:00"), DateTime.Parse("2025-04-01T13:00:00"));

        try
        {
            em.MarkEventAsActive(emp, "E2", res, wt);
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
        List<Event> events = new List<Event>
        {
            new ("E2", "Client1", new SetupTask(), "description2", "ToDo", null, new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Event newEvent = new Event("E1", "Client1", new InstallationTask(), "description", "InProgress");
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        EventManager em = new EventManager(events);
        em.ChangeEventAsignee(emp, "E2");
        Assert.AreEqual(emp.Id, em.Events[0].EmployeeId);
    }

    /// <summary>
    /// Tests if we can remove an employee from a specific event
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestRemoveCurrentEmployeeFromEvent()
    {
        List<Event> events = new List<Event>
        {
            new ("E2", "Client1", new SetupTask(), "description2", "ToDo", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Event newEvent = new Event("E1", "Client1", new InstallationTask(), "description", "InProgress");
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        EventManager em = new EventManager(events);
        em.RemoveCurrentEmployeeFromEvent(emp, "E2");
        Assert.AreEqual(null, em.Events[0].Employee);
    }

    /// <summary>
    /// Tests to make sure we can not remove an assigned employee if we are not that employee
    /// </summary>
    [TestMethod]
    public void TestRemoveCurrentEmployeeFromEvent_NotSameEmployee()
    {
        List<Event> events = new List<Event>
        {
            new ("E2", "Client1", new SetupTask(), "description2", "ToDo", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Event newEvent = new Event("E1", "Client1", new InstallationTask(), "description", "InProgress");
        User emp = new Employee("Employee2", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        EventManager em = new EventManager(events);
        try
        {
            em.RemoveCurrentEmployeeFromEvent(emp, "E2");
            Assert.Fail();
        }
        catch (Exception e)
        {
            Assert.AreEqual("Event with id E2 was not found or you are not the designated employee.", e.Message);
        }
    }
    
    /// <summary>
    /// Tests if we can view all the events that a specific employee is assigned to
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestViewEmployeeEvents()
    {
        List<Event> events = new List<Event>
        {
            new ("E1", "ClientA", new SetupTask(), "description1", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
                {
                    "Toolkit1",
                    "Toolkit2",
                    "CleaningKit1",
                }),
            new ("E2", "ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            }),
        };
        EventManager em = new EventManager(events);
        List<Event> newEvents = em.ViewEmployeeEvents("Employee4");
        string result = "";
        string expected = "E5\nE6\n";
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
        List<Event> events = new List<Event>
        {
            new ("E1", "ClientA", new SetupTask(), "description1", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
                {
                    "Toolkit1",
                    "Toolkit2",
                    "CleaningKit1",
                }),
            new ("E2", "ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2"
            }),
        };
        User emp = new Employee("Employee1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        Resource r = new CleaningResource("CleaningKit2", "Clean", new List<ProductInfo>());
        EventManager em = new EventManager(events);
        string result = "";
        List<Event> newEvents = em.ViewResourceEvents(emp, r.Id);
        string expected = "E4\nE6\n";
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
            new ("E1", "ClientA", new SetupTask(), "description1", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-06-01T10:00:00"), DateTime.Parse("2025-06-01T13:00:00")), new List<string>()
                {
                    "Toolkit1",
                    "Toolkit2",
                    "CleaningKit1",
                }),
            new ("E2", "ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            })
        };
        User admin = new Admin("A1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager");
        EventManager em = new EventManager(events);
        string result = "";
        WorkTime wt = new WorkTime(DateTime.Parse("2025-06-01T10:00:00"), DateTime.Parse("2025-06-01T13:00:00"));
        List<Event> newEvents = em.ViewEventsInDateRange(admin, wt);
        string expected = "E1\n";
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
            new ("E2", "ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            }),
        };
        Event newEvent = new Event("E1", "Client1", new InstallationTask(), "description", "ToDo");
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Radno");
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
            new ("E2", "Client1", new SetupTask(), "description2", "ToDo", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Event newEvent = new Event("E1", "Client1", new InstallationTask(), "description", "ToDo");
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Radno");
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
            new ("E2", "Client1", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Event newEvent = new Event("E1", "Client2", new InstallationTask(), "description", "ToDo");
        User client = new Client("Client1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Radno");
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
            new ("E2", "ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            }),
        };
        Event newEvent = new Event("E1", "Client1", new InstallationTask(), "description", "ToDo");
        User employee = new Employee("Employee1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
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
        Event desired = new("E1", "ClientA", new SetupTask(), "description1", "Completed", "Employee1", new WorkTime(
            DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
        {
            "Toolkit1",
            "Toolkit2",
            "CleaningKit1",
        });
        List<Event> events = new List<Event>
        {
            desired,
            new ("E2", "ClientA", new SetupTask(), "description2", "Completed", "Employee1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit3",
            }),
            new ("E3", "ClientC", new SetupTask(), "description3", "Completed", "Employee3", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "Completed", "Employee4", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            }),
        };
        EventManager em = new EventManager(events);
        User admin = new Admin("A1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager");
        Event result = em.GetSpecificEvent(admin, "E1");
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
            new ("E3", "ClientC", new SetupTask(), "description3", "ToDo", "Employee3", new WorkTime(
                DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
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
            new ("E3", "ClientC", new SetupTask(), "description3", "InProgress", "Employee2", new WorkTime(
                DateTime.Parse("2025-03-30T10:00:00"), DateTime.Parse("2025-03-30T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        EventManager em = new EventManager(events);
        User emp = new Employee("Employee2", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        em.MarkEventAsCompleted(emp, "E3");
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
            new ("E3", "ClientC", new SetupTask(), "description3", "InProgress", "Employee2", new WorkTime(
                DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        EventManager em = new EventManager(events);
        User emp = new Employee("Employee3", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager", new List<ITDesk.EventClasses.Task>()
        {
            new InstallationTask()
        }, new List<WorkTime>()
        {
            new WorkTime(DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
        }, new List<Review>());
        try
        {
            em.MarkEventAsCompleted(emp, "E3");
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
            new ("E2", "Client1", new SetupTask(), "description2", "Completed"),
            new ("E3", "ClientC", new SetupTask(), "description3", "InProgress", "Employee2", new WorkTime(
                DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        User admin = new Client("Client1", "Guy", "Dude", "Boy", "he", DateTime.Now, "Manager");
        EventManager em = new EventManager(events);
        Event ev = new Event("E2", "Client1", new InstallationTask(), "description3", "ToDo");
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

    /// <summary>
    /// Tests the findNextEventId method
    /// </summary>
    [TestMethod]
    public void TestFindNextEventId() {
        List<Event> events = new() {
            new ("E001", "ClientC", new SetupTask(), "description3", "InProgress", "Employee2", new WorkTime(
                DateTime.Parse("2025-03-01T10:00:00"), DateTime.Parse("2025-03-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E002", "ClientA", new SetupTask(), "description4", "Completed", "Employee2", new WorkTime(
                DateTime.Parse("2027-04-01T10:00:00"), DateTime.Parse("2027-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            })
        };
        EventManager em = new EventManager(events);
        string expected = "E003";
        Assert.AreEqual(expected, em.FindNextEventId());
    }

}
