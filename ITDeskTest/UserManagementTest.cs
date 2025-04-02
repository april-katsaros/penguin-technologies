using ITDesk;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class tests logic of methods in UserManagement class
/// </summary>
[TestClass]
public class UserManagementTest {
    /// <summary>
    /// Tests that users are properly added to the Users List
    /// </summary>
    [TestMethod]
    public void TestAddNewUser() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c = new Client("id", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c);

        User expected = c;
        User actual = u.Users.ElementAt(0);
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that users are properly added to the Users List
    /// </summary>
    [TestMethod]
    public void TestAddNewPassword() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Password p = new Password("id", null, null);
        
        u.AddNewPassword(p);

        Password expected = p;
        Password actual = u.Passwords.ElementAt(0);
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that users are properly retrieved when given the id of an existing user
    /// </summary>
    [TestMethod]
    public void TestGetUserById_ValidId() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("111", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("222", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c3 = new Client("333", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);
        u.AddNewUser(c2);
        u.AddNewUser(c3);

        User expected = c2;
        User? actual = u.GetUserById("222");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that an ArgumentException is thrown when trying to access a user with an id that doesnt exist
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "User with id 444 does not exist")]
    public void TestGetUserById_InvalidId() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("111", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("222", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c3 = new Client("333", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);
        u.AddNewUser(c2);
        u.AddNewUser(c3);

        User expected = c2;
        User? actual = u.GetUserById("444");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that false is returned when a username is available for use
    /// </summary>
    [TestMethod]
    public void TestFindUniqueUsername_Available() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("111", "user1", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("222", "user2", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c3 = new Client("333", "user3", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);
        u.AddNewUser(c2);
        u.AddNewUser(c3);

        bool expected = true;
        bool actual = u.FindUniqueUsername("user4");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that false is returned when a username is already in use
    /// </summary>
    [TestMethod]
    public void TestFindUniqueUsername_Unavailable() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("111", "user1", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("222", "user2", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c3 = new Client("333", "user3", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);
        u.AddNewUser(c2);
        u.AddNewUser(c3);

        bool expected = false;
        bool actual = u.FindUniqueUsername("user1");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that a user can be properly deleted
    /// </summary>
    [TestMethod]
    public void TestDeleteUser() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("c2", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        
        u.AddNewUser(c1);
        u.AddNewUser(c2);
        u.DeleteUser(c2);

        User? expected = null;
        User? actual = u.Users.Find(user => user.Id == "c2");
        Assert.AreEqual(expected, actual);
    }
    
    /// <summary>
    /// Tests that a user's password can be properly deleted
    /// </summary>
    [TestMethod]
    public void TestDeletePassword() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Password p = new Password("c1", null, null);

        u.AddNewUser(c1);
        u.DeletePassword(c1);

        Password? expected = null;
        Password? actual = u.Passwords.Find(password => password.UserId == "c1");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that a property is properly updated when all arguments are supplied properly
    /// </summary>
    [TestMethod]
    public void TestUpdateProperty() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        
        u.AddNewUser(c1);
        u.UpdateProperty(c1, "firstname", "April");

        string expected = "April";
        string actual = u.Users.ElementAt(0).FirstName;
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that an exception is thrown when the property is invalid
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "Property spicytuna not found")]
    public void TestUpdateProperty_InvalidProperty() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        
        u.AddNewUser(c1);
        u.UpdateProperty(c1, "spicytuna", "yesplease");
    }

    /// <summary>
    /// Tests that an exception is thrown when the value is invalid
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "First name cannot be empty")]
    public void TestUpdateProperty_InvalidValue() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);
        u.UpdateProperty(c1, "firstname", "");
    }

    /// <summary>
    /// Tests that true is returned when trying to update a property and all arguments are supplied properly
    /// </summary>
    [TestMethod]
    public void TestValidateUpdate() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);

        bool expected = true;
        bool actual = u.ValidateUpdate(c1, "firstname", "April");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that false is returned when trying to update a property of a user that isnt registered
    /// </summary>
    [TestMethod]
    public void TestValidateUpdate_UserUnregistered() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("c2", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);

        bool expected = false;
        bool actual = u.ValidateUpdate(c2, "firstname", "April");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that false is returned when trying to update a property that doesnt exist
    /// </summary>
    [TestMethod]
    public void TestValidateUpdate_InvalidProperty() {
       UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("c2", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);

        bool expected = false;
        bool actual = u.ValidateUpdate(c2, "pleaaaaase", "canihave");
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that false is returned when an invalid value is supplied
    /// </summary>
    [TestMethod]
    public void TestValidateUpdate_InvalidValue() {
        UserManagement u = new UserManagement(new List<User>(), new List<Password>());
        Client c1 = new Client("c1", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        Client c2 = new Client("c2", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");

        u.AddNewUser(c1);

        bool expected = false;
        bool actual = u.ValidateUpdate(c2, "firstname", "");
        Assert.AreEqual(expected, actual);
    }

}