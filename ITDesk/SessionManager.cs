namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This class deals with logging users in and out
/// </summary>
public class SessionManager {
    /// <summary>
    /// This method logs in a user by changing their IsActive boolean to true
    /// </summary>
    /// <param name="user">user to be logged in</param>
    public void LoginUser(User user) {
        user.IsActive = true;
    }

    /// <summary>
    /// This method logs out a user by changing their IsActive boolean to false
    /// </summary>
    /// <param name="user">user to be logged out</param>
    public void LogoutUser(User user) {
        user.IsActive = false;
    }
    
}