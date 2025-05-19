using ITDesk.UserClasses;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds all necessary tests for the Client class
/// </summary>
[TestClass]
public class ClientTest{
    /// <summary>
    /// Tests the tostring method
    /// </summary>
    [TestMethod]
    public void TestToString() {
        Client c = new Client("id", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        
        string expected = "username, firstName lastName (pronouns) - description";
        string actual = c.ToString();

        Assert.AreEqual(expected, actual);
    }
}