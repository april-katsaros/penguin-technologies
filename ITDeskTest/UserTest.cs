using ITDesk;
using ITDesk.UserClasses;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds all necessary tests for the User class
/// </summary>
[TestClass]
public class UserTest{
    /// <summary>
    /// Tests proper string is returned when a description is available
    /// </summary>
    [TestMethod]
    public void TestToString() {
        Client c = new Client("id", "username", "firstName", "lastName", "pronouns", new DateTime(0), "description");
        
        string expected = "username, firstName lastName (pronouns) - description";
        string actual = c.ToString();

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests proper string is returned when a description is empty
    /// </summary>
    [TestMethod]
    public void TestToString_DescriptionEmpty() {
        Client c = new Client("id", "username", "firstName", "lastName", "pronouns", new DateTime(0), "");
        
        string expected = "username, firstName lastName (pronouns)";
        string actual = c.ToString();

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests proper string is returned when a description is null
    /// </summary>
    [TestMethod]
    public void TestToString_DescriptionNull() {
        Client c = new Client("id", "username", "firstName", "lastName", "pronouns", new DateTime(0), null);
        
        string expected = "username, firstName lastName (pronouns)";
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

    /// <summary>
    /// Tests exception is thrown when username is too short
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Username must be between 3 and 15 characters!")]
    public void TestSetUsername_UsernameTooShort() {
        Client c = new Client("id", "a", "fname", "lname", "pronouns", new DateTime(0), "description");
    }

    /// <summary>
    /// Tests exception is thrown when username is too long
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Username must be between 3 and 15 characters!")]
    public void TestSetUsername_UsernameTooLong() {
        Client c = new Client("id", "aaaaaaaaaaaaaaaa", "fname", "lname", "pronouns", new DateTime(0), "description");
    }

    /// <summary>
    /// Tests username is set without extra spaces when the value has extra spaces
    /// </summary>
    [TestMethod]
    public void TestSetUsername_ExtraSpaces() {
        Client c = new Client("id", "tanoooki     ", "fname", "lname", "pronouns", new DateTime(0), "description");

        string expected = "tanoooki";
        string actual = c.Username;

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests exception is thrown when first name is empty
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "First name cannot be empty")]
    public void TestSetFirstName_NoFirstName() {
        Client c = new Client("id", "username", "", "lname", "pronouns", new DateTime(0), "description");
    }

    /// <summary>
    /// Tests exception is thrown when first name is only spaces
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "First name cannot be empty")]
    public void TestSetFirstName_SpaceFirstName() {
        Client c = new Client("id", "username", "          ", "lname", "pronouns", new DateTime(0), "description");
    }

    /// <summary>
    /// Tests exception is thrown when last name is empty
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Last name cannot be empty")]
    public void TestSetLastName_NoLastName() {
        Client c = new Client("id", "username", "fname", "", "pronouns", new DateTime(0), "description");
    }

    /// <summary>
    /// Tests exception is thrown when last name is only spaces
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Last name cannot be empty")]
    public void TestSetLastName_SpaceLastName() {
        Client c = new Client("id", "username", "          ", "lname", "pronouns", new DateTime(0), "description");
    }

    /// <summary>
    /// Tests that name is properly set using first name and last name
    /// </summary>
    [TestMethod]
    public void TestGetName() {
        Client c = new Client("id", "username", "April", "Katsaros", "pronouns", new DateTime(0), "description");

        string expected = "April Katsaros";
        string actual = c.Name;

        Assert.AreEqual(expected, actual);    
    }

    /// <summary>
    /// Tests exception is thrown when pronouns are empty
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Pronouns cannot be empty")]
    public void TestSetPronouns_NoPronouns() {
        Client c = new Client("id", "username", "fname", "lname", "", new DateTime(0), "description"); 
    }

    /// <summary>
    /// Tests exception is thrown when pronouns are only spaces
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Pronouns cannot be empty")]
    public void TestSetPronouns_SpacePronouns() {
        Client c = new Client("id", "username", "fname", "lname", "          ", new DateTime(0), "description"); 
    }

    /// <summary>
    /// Tests exception is thrown when description is too long
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Description cannot exceed 150 characters!")]
    public void TestSetDescription_DescriptionTooLong() {
        Client c = new Client("id", "username", "fname", "lname", "pronouns", new DateTime(0), "this is a description that is WAY too long and has no place with penguin technologies so this test better throw an argument out of range exception when i run it"); 
    }
}