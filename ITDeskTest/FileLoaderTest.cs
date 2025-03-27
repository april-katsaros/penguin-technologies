using ITDesk;
namespace ITDeskTest;

[TestClass]
public class FileLoaderTest
{
    public void TestLoadUsers()
    {
        IDataManager loader = new FileLoader();
        List<User> users = loader.LoadUsers();
        string desired =
            "CoolGuy1, Thomas Andy (he/him) - Someone who frequently needs IT help, wants to set up a server for minecraft\n" +
            "RadGal42, Margaret Jones (she/her) - Wazzzz poppin!!!!\n" +
            "SeriousDude01, John Pork (they/them) - The big boss of bosses\n" +
            "BigBrainGrad, Tin Ran (he/him) - Genius since birth\n";
        string result = "";
        foreach (User user in users)
        {
            result += user + "\n";
        }
        Assert.AreEqual(desired, result);
    }
}