// using ITDesk.UserClasses;

// namespace ITDeskTest;
// using ITDesk;

// /// <summary>
// /// Author: Tin Tran
// /// Class used to test the functionality of the authenticator class
// /// </summary>
// [TestClass]
// public class AuthenticatorTest {

//     /// <summary>
//     /// Tests if the HashPassword method returns a hashed password and salt that are not equal to the original password
//     /// </summary>
//     [TestMethod]
//     public void TestHashPassword() {
//         Authenticator a = new Authenticator();
//         string password = "password123";
//         (byte[] hash, byte[] salt) hashedPassword = a.HashPassword(password);
//         Assert.IsFalse(password.Equals(hashedPassword), "The hashed password should not be equal to the original password.");
//     }

//     /// <summary>
//     /// Tests if the VerifyPassword method works correctly by verifying a correct password and seeing if it returns true
//     /// </summary>
//     [TestMethod]
//     public void TestVerifyPassword_Correct() {
//         Authenticator a = new Authenticator();
//         string password = "password123";
//         (byte[] hashedPassword, byte[] salt) = a.HashPassword(password);
//         bool isVerified = a.VerifyPassword(password, hashedPassword, salt);
//         Assert.IsTrue(isVerified, "The password should be verified successfully.");
//     }

//     /// <summary>
//     /// Tests if the VerifyPassword method works correctly by verifying an incorrect password and seeing if it returns false
//     /// </summary>
//     [TestMethod]
//     public void TestVerifyPassword_Incorrect() {
//         Authenticator a = new Authenticator();
//         string password = "password123";
//         (byte[] hashedPassword, byte[] salt) = a.HashPassword(password);
//         string incorrectPassword = "wrongpassword";
//         bool isVerified = a.VerifyPassword(incorrectPassword, hashedPassword, salt);
//         Assert.IsFalse(isVerified, "The password should not be verified successfully.");
//     }

// }