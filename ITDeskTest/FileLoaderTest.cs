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
            "Id = TKR01\nName = The very first toolkit\nime Slots being used =  \nPhillipsHeadScrewDriver\nZipTies\nHammer\nPowerDrill";
        string result = resources[0].ToString();
        Assert.AreEqual(desired, result);
    }

    [TestMethod]
    public void TestLoadEvents()
    {
        IDataManager loader = new FileLoader();
        List<Event> events = loader.LoadEvents();
        string desired = @"------ Completed Event ------
                         Id: E001
                         Date: 2025-04-01T10:00:00-2025-04-01T13:00:00
                         Client: UC001
                         Employee: UE001
                         Address: 3905 Edouard Montpetit Blvd, Montreal, QC H3T 1L1
                         Task Type: Setup Task
                         Payment Type: Hourly
                         Resources: CAR01
                         Description: Need help with my minecraft servers";
        string result = events[0].ToString();
        Assert.AreEqual(desired, result);
    }
}