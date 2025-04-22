using ITDesk;
using ITDesk.UserClasses;
using ITDesk.DatabaseClasses;
using Moq;
using Microsoft.EntityFrameworkCore;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class tests logic of methods in UserManagement class
/// </summary>
[TestClass]
public class UserManagementTest {

    /// <summary>
    /// Creates a mock usermanagement class with a list of users to test the functionality of the UserManagement class
    /// </summary>
    /// <param name="mockSet">The Mock DbSet</param>
    /// <param name="mockContext">The mock context</param>
    /// <param name="users">The list of users to be used in the tests</param>
    /// <returns>Returns the mock usermanagement class</returns>
    private UserManagement GetMockUserManagement(Mock<DbSet<User>> mockSet, Mock<ITDeskContext> mockContext, List<User> users) {

        var data = users.AsQueryable();
        
        mockSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        
        mockContext.Setup(m => m.Users).Returns(mockSet.Object);
        return new UserManagement(mockContext.Object);
    }

    /// <summary>
    /// Generates a list of users to be used in the tests
    /// </summary>
    /// <param name="mockContext">The mock context</param>
    /// <returns>The list of users</returns>
    private List<User> GetTestUsers(Mock<ITDeskContext> mockContext) {
        List<User> users = new List<User>();
        users.Add(new Client(mockContext.Object, "testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client"));
        users.Add(new Employee(mockContext.Object, "testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
        new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>()));
        users.Add(new Admin(mockContext.Object, "testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test admin"));
        return users;
    }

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

    /// <summary>
    /// Tests the find next user id method with clients
    /// </summary>
    [TestMethod]
    public void TestFindNextUserId_Clients() {
        List<User> users = new List<User>() {
            new Client("UC001", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
            new Client("UC002", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
            new Client("UC003", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
        };
        UserManagement um = new UserManagement(users, new List<Password>());
        string expected = "UC004";
        Assert.AreEqual(expected, um.FindNextUserId("Client"), "The next user id is not correct.");
    }

    /// <summary>
    /// Tests the find next user id method with admins
    /// </summary>
    [TestMethod]
    public void TestFindNextUserId_Admins() {
        List<User> users = new List<User>() {
            new Admin("UA001", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
            new Admin("UA002", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
            new Admin("UA003", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
        };
        UserManagement um = new UserManagement(users, new List<Password>());
        string expected = "UA004";
        Assert.AreEqual(expected, um.FindNextUserId("Admin"), "The next user id is not correct.");
    }

    /// <summary>
    /// Tests the find next user id method with employees
    /// </summary>
    [TestMethod]
    public void TestFindNextUserId_Employees() {
        List<User> users = new List<User>() {
            new Employee("UE001", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc", new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>()),
            new Employee("UE002", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc", new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>()),
            new Employee("UE003", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc", new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>()),
        };
        UserManagement um = new UserManagement(users, new List<Password>());
        string expected = "UE004";
        Assert.AreEqual(expected, um.FindNextUserId("Employee"), "The next user id is not correct.");
    }

    /// <summary>
    /// Tests the update password method to see if it works as intended or not
    /// </summary>
    [TestMethod]
    public void TestUpdatePassword() {
        List<User> users = new List<User>() {
            new Admin("UA001", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
        };
        UserManagement um = new UserManagement(users, new List<Password>());
        Authenticator a = new Authenticator();
        (byte[] hash, byte[] salt) oldHash = a.HashPassword("passwordString");
        Password oldPassword = new Password(um.Users[0].Id, oldHash.hash, oldHash.salt);
        um.AddNewPassword(oldPassword);
        (byte[] hash, byte[] salt) newHash = a.HashPassword("newPasswordString");
        Password newPassword = new Password(um.Users[0].Id, newHash.hash, newHash.salt);
        um.UpdatePassword(um.Users[0].Id, newPassword);
        Assert.AreEqual(um.Passwords[0], newPassword, "The old password object should be updated to the new one");
        Assert.IsTrue(a.VerifyPassword("newPasswordString", um.Passwords[0].Hash, um.Passwords[0].Salt), "The users password should now be set to the new password");
    }

    /// <summary>
    /// Tests the update password method to see if it throws an argument exception if the user is not in the users list
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "A user that is not in the list should not be able to update their password")]
    public void TestUpdatePassword_UserNotInList() {
        Admin admin = new Admin("UA001", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc");
        UserManagement um = new UserManagement(new List<User>(), new List<Password>());
        Authenticator a = new Authenticator();
        (byte[] hash, byte[] salt) hash = a.HashPassword("newPasswordString");
        Password password = new Password(admin.Id, hash.hash, hash.salt);
        um.UpdatePassword(admin.Id, password);
    }

    /// <summary>
    /// Tests the update password method to see if it throws an argument exception if the user does not yet have a password
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "A user that does not have a password in the list should not be able to update their password")]
    public void TestUpdatePassword_UserDoesNotHavePassword() {
        List<User> users = new List<User>() {
            new Admin("UA001", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc"),
        };
        UserManagement um = new UserManagement(users, new List<Password>());
        Authenticator a = new Authenticator();
        (byte[] hash, byte[] salt) hash = a.HashPassword("newPasswordString");
        Password password = new Password(um.Users[0].Id, hash.hash, hash.salt);
        um.UpdatePassword(um.Users[0].Id, password);
    }

}