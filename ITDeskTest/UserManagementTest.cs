namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class
/// </summary>
[TestClass]
public class UserManagementTest {
    /// <summary>
    /// Tests that an error message is given when a user tries to change their password to their current password
    /// </summary>
    [TestMethod]
    public void TestUpdatePassword_SamePassword() {

    }


    /// <summary>
    /// Tests that a user's password is not updated when the password doesn't meet the length or character requirements
    /// </summary>
    [TestMethod]
    public void TestUpdatePassword_InvalidPassword() {

    }

    /// <summary>
    /// Tests that a user's password successfully updates when they give a valid password
    /// </summary>
    [TestMethod]
    public void TestUpdatePassword_ValidPassword() {

    }

    /// <summary>
    /// Tests that a user's description is not updated when they give a description that does not meet the length requirement
    /// </summary>
    [TestMethod]
    public void TestUpdateDescription_InvalidDescription() {

    }

    /// <summary>
    /// Tests that a user's description successfully updates when they give a valid description
    /// </summary>
    [TestMethod]
    public void TestUpdateDescription_ValidDescription() {

    }

    /// <summary>
    /// Tests that a user is successfully deleted when they supply the correct password
    /// </summary>
    [TestMethod]
    public void TestDeleteUser_CorrectPassword() {

    }

    /// <summary>
    /// Tests that a user is not deleted when they supply the incorrect password
    /// </summary>
    [TestMethod]
    public void TestDeleteUser_IncorrectPassword() {

    }
}