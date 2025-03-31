using ITDesk;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds all necessary tests for the User class
/// </summary>
[TestClass]
public class UserTest{
    /// <summary>
    /// Test for the expression bodied property DateOfBirth which uses the current date to calculate the user's age
    /// </summary>
    [TestMethod]
    public void TestToString() {
        Client c = new Client("id", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        
        string expected = "username, firstName lastName (pronouns) - description";
        string actual = c.ToString();

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests the Age expression body
    /// </summary>
    [TestMethod]
    public void TestCalculateAgeFromDateOfBirth() {
        Client c = new Client("id", "username", "firstName", "lastName", "pronouns", new DateTime(2005, 4, 12), "description");

        int expected = 19;
        int actual = c.Age;

        Assert.AreEqual(expected, actual);
    }
}