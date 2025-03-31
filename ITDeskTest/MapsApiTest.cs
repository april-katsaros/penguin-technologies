// using ITDesk;

// namespace ITDeskTest;

// [TestClass]
// public class MapsApiTest
// {
//     [TestMethod]
//     public void TestGetRouteResults()
//     {
//         MapsApi api = new MapsApi();
//         string destination = "3905 Edouard Montpetit Blvd, Montreal, QC H3T 1L1";
//         MapsApi.RouteResult desired = new MapsApi.RouteResult()
//         {
//             Distance = 4919,
//             Duration = "14 mins"
//         };
//         MapsApi.RouteResult result = api.GetRouteResults(destination).Result;
//         Assert.IsTrue(desired.ToString().Equals(result.ToString()));
//     }
// }