namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This class deals with logging users in and out
/// </summary>
public class SessionManager {
    /// <summary>
    /// This method logs in a user by changing their IsActive boolean to true
    /// </summary>
    /// <param name="username">user to be logged in</param>
    public void LoginUser(string username) {
        username.IsActive = true;
    }

    /// <summary>
    /// This method logs out a user by changing their IsActive boolean to false
    /// </summary>
    /// <param name="username">user to be logged out</param>
    public void LogoutUser(string username) {
        username.IsActive = false;
    }
    
    /// <summary>
    /// This method takes in all necessary parameters to register the user in the database
    /// </summary>
    /// <param name="username">user's username</param>
    /// <param name="firstName">user's first name</param>
    /// <param name="lastName">user's last name</param>
    /// <param name="dateOfBirth">user's date of birth</param>
    /// <param name="description">short description of the user</param>
    public void RegisterNewUser(string username, string firstName, string lastName, string dateOfBirth, string description) {

    }
}