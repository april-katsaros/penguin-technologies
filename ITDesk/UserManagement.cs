namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This represents actions a user may want to do to update account information 
/// </summary>
public class UserManagement {
    /// <summary>
    /// This method allows a user to update their password by prompting them to enter a new one.
    /// The password may not be the same as their current password.
    /// </summary>
    public void UpdatePassword() {

    }

    /// <summary>
    /// This method allows a user to update their description
    /// </summary>
    public void UpdateDescription(User user, string description) {
        try {
            user.Description = description;
        }
        catch (ArgumentOutOfRangeException e) {
            Console.WriteLine(e.Message);
        }
    }

    /// <summary>
    /// This method allows a user to delete their account which requires them to correctly supply their password to ensure it's them
    /// </summary>
    public void DeleteUser() {

    }
}