using ITDesk;
namespace ITDeskTest;

[TestClass]
public class FileLoaderTest
{
    [TestMethod]
    public void TestLoadUsers()
    {
        IDataManager loader = new FileLoader();
        List<User> users = loader.LoadUsers();
        string desired = 
            "CoolGuy1, Thomas Andy (he/him) - Someone who frequently needs IT help, wants to set up a server for minecraft";
        string result = users[0].ToString();
        Assert.AreEqual(desired, result);
    }

    [TestMethod]
    public void TestLoadResources()
    {
        IDataManager loader = new FileLoader();
        List<Resource> resources = loader.LoadResources();
        string desired =
            "Id = TKR01\nName = The very first toolkit\nTime Slots being used = \nPhillipsHeadScrewDriver\nZipTies\nHammer\nPowerDrill\n";
        string result = resources[0].ToString();
        Assert.AreEqual(desired, result);
    }

    /// <summary>
    /// THIS MAY FAIL SINCE IT GETS THE CURRENT DURATION AND DISTANCE
    /// </summary>
    [TestMethod]
    public void TestLoadEvents()
    {
        IDataManager loader = new FileLoader();
        List<Event> events = loader.LoadEvents();
        string desired = "------ Completed Event ------\n" +
                         "\tId: E001\n" +
                         "\tDate: 01/04/2025 10:00:00-01/04/2025 13:00:00\n" +
                         "\tClient: UC001\n" +
                         "\tEmployee: UE001\n" +
                         "\tAddress: 3905 Edouard Montpetit Blvd, Montreal, QC H3T 1L1\n" +
                         "\tTask Type: Setup Task\n" +
                         "\tPayment Type: Hourly\n" +
                         "\tResources: CAR01\n" +
                         "\tDescription: Need help with my minecraft servers\n" +
                         "\tDuration: 14 mins\n" +
                         "\tDistance: 4919m";
        string result = events[0].ToString();
        Assert.AreEqual(desired, result);
    }
}