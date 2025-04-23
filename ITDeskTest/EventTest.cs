// using ITDesk;
// using ITDesk.EventClasses;
// using ITDesk.ResourceClasses;

// namespace ITDeskTest;

// /// <summary>
// /// Author: Khymari Sandy
// /// This class is used to test the various specific functionalities of the event class
// /// </summary>
// [TestClass]
// public class EventTest
// {
//     /// <summary>
//     /// Tests the total cost of an event if the event does not need us to transport to the client
//     /// </summary>
//     /// <returns></returns>
//     [TestMethod]
//     public void TestCalculateTotalCost_Local()
//     {
//         SetupTask task = new SetupTask();
//         List<WorkTime> workTimes = new List<WorkTime>
//         {
//             new (DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
//         };
//         ResourceManager rm = new ResourceManager(new List<Resource>
//         {
//             new ToolKitResource("Kit", workTimes, new List<Tool>
//             {
//                 Tool.Hammer,
//                 Tool.PowerDrill
//             })
//         });
//         Event @event = new Event("Client", task, "Test description", "Completed", "Employee", workTimes[0], new List<string>(){rm.Resources[0].Id});
//         Assert.AreEqual(@event.TotalCost(rm), 172.5);
//     }

//     /// <summary>
//     /// Tests if the total cost of an event if the event requires the employee to transport to the client
//     /// </summary>
//     /// <returns></returns>
//     [TestMethod]
//     public void TestCalculateTotalCost_Remote()
//     {
//         SetupTask task = new SetupTask();
//         List<WorkTime> workTimes = new List<WorkTime>
//         {
//             new (DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00"))
//         };
//         ResourceManager rm = new ResourceManager(new List<Resource>
//         {
//             new CarResource("Car A", workTimes, 80, 0.086)
//         });
        
//         MapsApi.RouteResult rR = new MapsApi.RouteResult
//         {
//             Distance = 4919,
//             Duration = "14 mins"
//         };
//         Event @event = new MoqRemoteEvent("Client", task, "description", "Location","Completed", "Employee", workTimes[0], new List<string>(){rm.Resources[0].Id}, rR);
//         Assert.AreEqual(188.6, @event.TotalCost(rm));
//     }
// }