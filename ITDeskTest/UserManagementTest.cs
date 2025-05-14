using ITDesk;
using ITDesk.UserClasses;
using ITDesk.DatabaseClasses;
using Moq;
using Microsoft.EntityFrameworkCore;
using ITDesk.EventClasses;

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
    /// <param name="mockUserSet">The Mock DbSet for users</param>
    /// <param name="mockPasswordSet">The Mock DbSet for passwords</param>
    /// <param name="mockContext">The mock context</param>
    /// <param name="users">The list of users to be used in the tests</param>
    /// <param name="users">The list of passwords to be used in the tests</param>
    /// <returns>Returns the mock usermanagement class</returns>
    private UserManagement GetMockUserManagement(Mock<DbSet<User>> mockUserSet, Mock<DbSet<Password>> mockPasswordSet, Mock<ITDeskContext> mockContext, List<User> users, List<Password> passwords) {

        var userData = users.AsQueryable();
        mockUserSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(userData.Provider);
        mockUserSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(userData.Expression);
        mockUserSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(userData.ElementType);
        mockUserSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(() => userData.GetEnumerator());
        mockUserSet.Setup(m => m.Add(It.IsAny<User>())).Callback<User>(u => users.Add(u));
        
        var passwordData = passwords.AsQueryable();
        mockPasswordSet.As<IQueryable<Password>>().Setup(m => m.Provider).Returns(passwordData.Provider);
        mockPasswordSet.As<IQueryable<Password>>().Setup(m => m.Expression).Returns(passwordData.Expression);
        mockPasswordSet.As<IQueryable<Password>>().Setup(m => m.ElementType).Returns(passwordData.ElementType);
        mockPasswordSet.As<IQueryable<Password>>().Setup(m => m.GetEnumerator()).Returns(() => passwordData.GetEnumerator());
        mockPasswordSet.Setup(m => m.Add(It.IsAny<Password>())).Callback<Password>(p => passwords.Add(p));
        
        mockContext.Setup(m => m.Users).Returns(mockUserSet.Object);
        mockContext.Setup(m => m.Passwords).Returns(mockPasswordSet.Object);
        return new UserManagement(mockContext.Object);
    }

    /// <summary>
    /// Sets up the mock context for the employee
    /// </summary>
    /// <param name="context">The mock context</param>
    private void SetupMockEmployeeContext(Mock<ITDeskContext> context) {
        List<WorkTime> workTimes = new();
        var mockWorkTimeSet = new Mock<DbSet<WorkTime>>();
        
        var  workTimeData = workTimes.AsQueryable();
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Provider).Returns(workTimeData.Provider);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.Expression).Returns(workTimeData.Expression);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.ElementType).Returns(workTimeData.ElementType);
        mockWorkTimeSet.As<IQueryable<WorkTime>>().Setup(m => m.GetEnumerator()).Returns(() => workTimeData.GetEnumerator());
        mockWorkTimeSet.Setup(m => m.Add(It.IsAny<WorkTime>())).Callback<WorkTime>(wt => workTimes.Add(wt));
        
        List<ITDesk.EventClasses.Task> tasks = new();
        var mockTaskSet = new Mock<DbSet<ITDesk.EventClasses.Task>>();
        
        var taskData = tasks.AsQueryable();
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Provider).Returns(taskData.Provider);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.Expression).Returns(taskData.Expression);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.ElementType).Returns(taskData.ElementType);
        mockTaskSet.As<IQueryable<ITDesk.EventClasses.Task>>().Setup(m => m.GetEnumerator()).Returns(() => taskData.GetEnumerator());
        mockTaskSet.Setup(m => m.Add(It.IsAny<ITDesk.EventClasses.Task>())).Callback<ITDesk.EventClasses.Task>(t => tasks.Add(t));
        
        List<Review> reviews = new();
        var mockReviewSet = new Mock<DbSet<Review>>();

        var reviewData = reviews.AsQueryable();
        mockReviewSet.As<IQueryable<Review>>().Setup(m => m.Provider).Returns(reviewData.Provider);
        mockReviewSet.As<IQueryable<Review>>().Setup(m => m.Expression).Returns(reviewData.Expression);
        mockReviewSet.As<IQueryable<Review>>().Setup(m => m.ElementType).Returns(reviewData.ElementType);
        mockReviewSet.As<IQueryable<Review>>().Setup(m => m.GetEnumerator()).Returns(() => reviewData.GetEnumerator());
        mockReviewSet.Setup(m => m.Add(It.IsAny<Review>())).Callback<Review>(r => reviews.Add(r));
        
        List<Event> events = new();
        var mockEventSet = new Mock<DbSet<Event>>();
        
        var eventData = events.AsQueryable();
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventData.Provider);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventData.Expression);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventData.ElementType);
        mockEventSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(() => eventData.GetEnumerator());
        mockEventSet.Setup(m => m.Add(It.IsAny<Event>())).Callback<Event>(e => events.Add(e));

        context.Setup(m => m.WorkTime).Returns(mockWorkTimeSet.Object);
        context.Setup(m => m.Tasks).Returns(mockTaskSet.Object);
        context.Setup(m => m.Reviews).Returns(mockReviewSet.Object);
        context.Setup(m => m.Events).Returns(mockEventSet.Object);
    }

    /// <summary>
    /// Generates a list of users to be used in the tests
    /// </summary>
    /// <returns>The list of users</returns>
    private List<User> GetTestUsers() {
        List<User> users = new List<User>();
        users.Add(new Client("testId1", "testUser1", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client"));
        users.Add(new Employee("testId2", "testUser2", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
        new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>()));
        users.Add(new Admin("testId3", "testUser3", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test admin"));
        return users;
    }

    /// <summary>
    /// Tests that users are properly added to the database
    /// </summary>
    [TestMethod]
    public void TestAddNewUser() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());
    
        um.AddNewUser(new Client("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client"));

        mockSet.Verify(m => m.Add(It.IsAny<User>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Tests that users are properly added to the database
    /// </summary>
    [TestMethod]
    public void TestAddNewPassword() {
        var mockSet = new Mock<DbSet<Password>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(new Mock<DbSet<User>>(), mockSet, mockContext, GetTestUsers(), new List<Password>());
        
        Password p = new Password("id", null, null);
        
        um.AddNewPassword(p);

        mockSet.Verify(m => m.Add(It.IsAny<Password>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Tests that users are properly retrieved when given the id of an existing user
    /// </summary>
    [TestMethod]
    public void TestGetUserById_ValidId() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        User retrieved = um.GetUserById("testId1");
        
        Assert.IsNotNull(retrieved, "The retrieved user should not be null.");
        Assert.AreEqual("testId1", retrieved.Id, "The id of the retrieved user is not correct.");
    }

    /// <summary>
    /// Tests that employee fields are properly retrieved by id
    /// </summary>
    [TestMethod]
    public void TestGetUserById_Employee() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        SetupMockEmployeeContext(mockContext);
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());
    
        Employee emp = new Employee("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client", new(), new(), new());
        um.AddNewUser(emp);
        
        List<WorkTime> workTimes = DateTimeListGenerator.GenerateWorkTimes(9, 30, 17, 30, 2028);
        foreach (WorkTime wt in workTimes) {
            wt.Employees.Add(emp);
            mockContext.Object.WorkTime.Add(wt);
        }

        List<ITDesk.EventClasses.Task> tasks = new() {new SetupTask(), new RepairTask(), new InstallationTask()};
        foreach (ITDesk.EventClasses.Task t in tasks) {
            t.Employees.Add(emp);
            mockContext.Object.Tasks.Add(t);
        }

        List<Review> reviews = new() {new Review("testId1", "review", 5, "testId")};   
        foreach (Review r in reviews) {
            r.Employee = emp;
            mockContext.Object.Reviews.Add(r);
        }

        Employee retrieved = (Employee)um.GetUserById("testId");
        
        Assert.AreEqual(workTimes.Count, retrieved.WorkingHours.Count, "The number of work times is not correct.");
        Assert.AreEqual(tasks.Count, retrieved.Specialties.Count, "The number of tasks is not correct.");
        Assert.AreEqual(reviews.Count, retrieved.Reviews.Count, "The number of reviews is not correct.");
    }

    /// <summary>
    /// Tests that an ArgumentException is thrown when trying to access a user with an id that doesnt exist
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "User with id FakeId does not exist")]
    public void TestGetUserById_InvalidId() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        User retrieved = um.GetUserById("FakeId");
    }

    /// <summary>
    /// Tests that users are properly retrieved when given the username of an existing user
    /// </summary>
    [TestMethod]
    public void TestGetUserByUsername_ValidUsername() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        User retrieved = um.GetUserByUsername("testUser1");
        
        Assert.IsNotNull(retrieved, "The retrieved user should not be null.");
        Assert.AreEqual("testId1", retrieved.Id, "The id of the retrieved user is not correct.");
    }

    /// <summary>
    /// Tests that employee fields are properly retrieved by username
    /// </summary>
    [TestMethod]
    public void TestGetUserByUsername_Employee() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        SetupMockEmployeeContext(mockContext);
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());
    
        Employee emp = new Employee("testId", "testUser5", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client", new(), new(), new());
        um.AddNewUser(emp);
        
        List<WorkTime> workTimes = DateTimeListGenerator.GenerateWorkTimes(9, 30, 17, 30, 2028);
        foreach (WorkTime wt in workTimes) {
            wt.Employees.Add(emp);
            mockContext.Object.WorkTime.Add(wt);
        }

        List<ITDesk.EventClasses.Task> tasks = new() {new SetupTask(), new RepairTask(), new InstallationTask()};
        foreach (ITDesk.EventClasses.Task t in tasks) {
            t.Employees.Add(emp);
            mockContext.Object.Tasks.Add(t);
        }

        List<Review> reviews = new() {new Review("testId1", "review", 5, "testId")};   
        foreach (Review r in reviews) {
            r.Employee = emp;
            mockContext.Object.Reviews.Add(r);
        }

        Employee retrieved = (Employee)um.GetUserByUsername("testUser5");
        
        Assert.AreEqual(workTimes.Count, retrieved.WorkingHours.Count, "The number of work times is not correct.");
        Assert.AreEqual(tasks.Count, retrieved.Specialties.Count, "The number of tasks is not correct.");
        Assert.AreEqual(reviews.Count, retrieved.Reviews.Count, "The number of reviews is not correct.");
    }

    /// <summary>
    /// Tests that an ArgumentException is thrown when trying to access a user with a username that doesnt exist
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "User with username FakeUsername does not exist")]
    public void TestGetUserByUsername_InvalidUsername() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        User retrieved = um.GetUserByUsername("FakeUsername");
    }

    /// <summary>
    /// Tests that false is returned when a username is available for use
    /// </summary>
    [TestMethod]
    public void TestFindUniqueUsername_Available() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        bool result = um.FindUniqueUsername("UNIQUE_USERNAME_THAT_IS_NOT_IN_DB");
        
        Assert.IsTrue(result, "The username should be available.");
    }

    /// <summary>
    /// Tests that false is returned when a username is already in use
    /// </summary>
    [TestMethod]
    public void TestFindUniqueUsername_Unavailable() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());
    
        um.AddNewUser(new Client("testId", "testUserName", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client"));

        bool result = um.FindUniqueUsername("testUserName");
        
        Assert.IsFalse(result, "The username should not be available.");
    }

    /// <summary>
    /// Tests that a user can be properly deleted
    /// </summary>
    [TestMethod]
    public void TestDeleteUser() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        List<User> testUsers = GetTestUsers();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, testUsers, new List<Password>());

        um.DeleteUser(testUsers[0]);
        
        mockSet.Verify(m => m.Remove(It.IsAny<User>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }
    
    /// <summary>
    /// Tests that a user's password can be properly deleted
    /// </summary>
    [TestMethod]
    public void TestDeletePassword() {
        var mockSet = new Mock<DbSet<Password>>();
        var mockContext = new Mock<ITDeskContext>();
        Password p = new Password("testId1", null, null);
        UserManagement um = GetMockUserManagement(new Mock<DbSet<User>>(), mockSet, mockContext, GetTestUsers(), new List<Password>(){p});

        um.RemovePassword(p);

        mockSet.Verify(m => m.Remove(It.IsAny<Password>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Tests that the username is properly updated when all arguments are supplied properly
    /// </summary>
    [TestMethod]
    public void TestUpdateProperty_FirstName() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        Client newClient = new Client("Id", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");
        um.AddNewUser(newClient);

        um.UpdateProperty(newClient, "firstName", "newFirstName");

        // Twice because a user is added before
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
        Assert.AreEqual("newFirstName", um.GetUserById(newClient.Id).FirstName, "The user's first name should be updated");
    }

    /// <summary>
    /// Tests that the pronouns are properly updated when all arguments are supplied properly
    /// </summary>
    [TestMethod]
    public void TestUpdateProperty_Pronouns() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        Client newClient = new Client("Id", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");
        um.AddNewUser(newClient);

        um.UpdateProperty(newClient, "pronouns", "she/her");

        // Twice because a user is added before
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
        
        Assert.AreEqual("she/her", um.GetUserById(newClient.Id).Pronouns, "The user's pronouns should be updated");
    }

    /// <summary>
    /// Tests that the description is properly updated when all arguments are supplied properly
    /// </summary>
    [TestMethod]
    public void TestUpdateProperty_Description() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        Client newClient = new Client("Id", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");
        um.AddNewUser(newClient);

        um.UpdateProperty(newClient, "description", "newDescription");

        // Twice because a user is added before
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
        
        Assert.AreEqual("newDescription", um.GetUserById(newClient.Id).Description, "The user's description should be updated");
    }

    /// <summary>
    /// Tests that an exception is thrown when the property is invalid
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The property should be either firstName, pronouns, or description")]
    public void TestUpdateProperty_InvalidProperty() {
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, GetTestUsers(), new List<Password>());

        Client newClient = new Client("Id", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");
        um.AddNewUser(newClient);

        um.UpdateProperty(newClient, "spicytuna", "newDescription");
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

        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, users, new List<Password>());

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
        
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, users, new List<Password>());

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
        
        var mockSet = new Mock<DbSet<User>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(mockSet, new Mock<DbSet<Password>>(), mockContext, users, new List<Password>());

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
        
        var mockSet = new Mock<DbSet<Password>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(new Mock<DbSet<User>>(), mockSet, mockContext, users, new List<Password>());

        Authenticator a = new Authenticator();
        (byte[] hash, byte[] salt) oldHash = a.HashPassword("passwordString");
        Password oldPassword = new Password(users[0].Id, oldHash.hash, oldHash.salt);
        um.AddNewPassword(oldPassword);

        (byte[] hash, byte[] salt) newHash = a.HashPassword("newPasswordString");
        Password newPassword = new Password(users[0].Id, newHash.hash, newHash.salt);
        um.UpdatePassword(users[0].Id, newPassword);
        
        Assert.AreEqual(um.GetPassword(users[0].Id).Hash, newPassword.Hash, "The users password hash should be updated to the new one");
        Assert.AreEqual(um.GetPassword(users[0].Id).Salt, newPassword.Salt, "The users password salt should be updated to the new one");
        //Assert.IsTrue(a.VerifyPassword("newPasswordString", um.GetPassword(users[0].Id).Hash, um.GetPassword(users[0].Id).Salt), "The users password should now be set to the new password");

        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }

    /// <summary>
    /// Tests the update password method to see if it throws an argument exception if the user is not in the database
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "A user that is not in the database should not be able to update their password")]
    public void TestUpdatePassword_UserNotInList() {
        Admin admin = new Admin("UA001", "username", "fname", "lname", "test/user", new DateTime(2006,04,05), "desc");
        
        var mockSet = new Mock<DbSet<Password>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(new Mock<DbSet<User>>(), mockSet, mockContext, new List<User>(), new List<Password>());
        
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

        var mockSet = new Mock<DbSet<Password>>();
        var mockContext = new Mock<ITDeskContext>();
        UserManagement um = GetMockUserManagement(new Mock<DbSet<User>>(), mockSet, mockContext, users, new List<Password>());

        Authenticator a = new Authenticator();
        (byte[] hash, byte[] salt) hash = a.HashPassword("newPasswordString");
        Password password = new Password(users[0].Id, hash.hash, hash.salt);

        um.UpdatePassword(users[0].Id, password);
    }

}