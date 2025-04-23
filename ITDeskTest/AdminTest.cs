using ITDesk.UserClasses;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds tests for the Admin class 
/// </summary>
[TestClass]
public class AdminTest{
    /// <summary>
    /// Tests the toString method
    /// </summary>
    [TestMethod]
    public void TestToString() {
        Admin a = new Admin("id", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        
        string expected = "username, firstName lastName (pronouns) - description";
        string actual = a.ToString();

        Assert.AreEqual(expected, actual);
    }
}