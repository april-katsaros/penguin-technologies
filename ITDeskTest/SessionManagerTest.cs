using ITDesk;
using ITDesk.UserClasses;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds necessary tests for the SessionManager class
/// </summary>
[TestClass]
public class SessionManagerTest {
    /// <summary>
    /// Tests that a user's isActive boolean in successfully changed to true when logged in
    /// </summary>
    [TestMethod]
    public void TestLoginUser() {
        SessionManager s = new SessionManager();
        Admin a = new Admin("1", "username", "firstname", "lastname", "she/her", new DateTime(0), "description");

        s.LoginUser(a);

        User expected = a;
        User? actual = s.ActiveUser;

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that a user's isActive boolean in successfully changed to false when logged out
    /// </summary>
    [TestMethod]
    public void TestLogoutUser() {
        SessionManager s = new SessionManager();
        Admin a = new Admin("1", "username", "firstname", "lastname", "she/her", new DateTime(0), "description");

        s.LoginUser(a);
        s.LogoutUser();

        User? expected = null;
        User? actual = s.ActiveUser;

        Assert.AreEqual(expected, actual);
    }

}