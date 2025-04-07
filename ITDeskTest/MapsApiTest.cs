using ITDesk.EventClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This class is to test the functionality of the 
/// </summary>
[TestClass]
public class MapsApiTest
{/*
    /// <summary>
    /// Test to make sure the api works as intended
    /// </summary>
    [TestMethod]
    public void TestGetRouteResults()
    {
        MapsApi api = new MapsApi();
        string origin = "1455 Blvd. De Maisonneuve Ouest, Montreal, Quebec H3G 1M8";
        MapsApi.RouteResult desired = new MapsApi.RouteResult()
        {
            Distance = 2053,
            Duration = "8 mins"
        };
        MapsApi.RouteResult result = api.GetRouteResults(origin).Result;
        Assert.IsTrue(desired.ToString().Equals(result.ToString()));
    }

    [TestMethod]
    public void TestGetLocation()
    {
        MapsApi api = new MapsApi();
        string origin = "1455 Blvd. De Maisonneuve Ouest, Montreal, Quebec H3G 1M8";
        var (lat, lon) = GetLocation(origin).GetAwaiter().GetResult();
        var (deslat, deslon) = (45.4970945, -73.5785038);
        Assert.AreEqual((lat, lon), (deslat, deslon));
    }

    private async Task<(double lat, double lon)> GetLocation(string origin)
    {
        MapsApi api = new MapsApi();
        return api.GetLocation(origin).Result;
    }*/
}