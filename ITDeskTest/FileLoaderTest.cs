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
        
    }
}