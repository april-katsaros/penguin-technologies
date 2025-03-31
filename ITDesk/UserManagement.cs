namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This represents actions a user may want to do to update account information 
/// </summary>
public class UserManagement {
    public readonly List<User> Users;

    /// <summary>
    /// Returns user with the given id or null if no user is found
    /// </summary>
    /// <param name="id">user's id</param>
    public User? GetUser(string id) {
        User? user = Users.Find(user => user.Id == id);
        if (user == null) {
            Console.WriteLine($"User with id {id} does not exist");
        }
        return user;
    }

    /// <summary>
    /// Searches Users property for a user with input username, returns true if the username is available and false if it's not
    /// </summary>
    /// <param name="username"></param>
    /// <returns></returns>
    public bool FindUniqueUsername(string username) {
        if (Users.Find(user => user.Username == username) == null) {
            return true;
        }
        return false;
    }

    /// <summary>
    /// Adds input user to Users List
    /// </summary>
    /// <param name="user">user object</param>
    public void AddNewUser(User user) {
        Users.Add(user);
    }

    /// <summary>
    /// Checks if user is registered and returns true if updated successfully, returns false if not
    /// </summary>
    /// <param name="user">user object</param>
    /// <param name="property">property to be updated</param>
    /// <param name="value">value to update property to</param>
    /// <returns>bool username updated successfully or unsuccessfully</returns>
    public bool ValidateUpdate(User user, string property, string value) {
        if (Users.Contains(user)) {
            try {
                UpdateProperty(user, property, value);
                return true;
            }
            catch (ArgumentOutOfRangeException e) {
                Console.WriteLine(e.Message);
            }
        }
        return false;
    }

    /// <summary>
    /// Updates property 'property' to value 'value'
    /// </summary>
    /// <param name="user">user object</param>
    /// <param name="property">property to be updated</param>
    /// <param name="value">value to update property to</param>
    public void UpdateProperty(User user, string property, string value) {
        switch (property.ToLower()) {
            case "username":
                user.Username = value;
                break;
            case "firstname":
                user.FirstName = value;
                break;
            case "pronouns":
                user.Pronouns = value;
                break;
            case "description":
                user.Description = value;
                break;
            default:
                Console.Write("Property not found");
                break;
        }
    }

    /// <summary>
    /// This method allows a user to delete their account which requires them to correctly supply their password to ensure it's them
    /// </summary>
    public void DeleteUser(User user) {
        Users.Remove(user);
    }

    /// <summary>
    /// Creates a new password object with updated values because a password object itself has read-only fields
    /// </summary>
    /// <param name="user">The user changing the password</param>
    /// <param name="password">The password object associated with the user</param>
    /// <param name="newPassword">The new password created by the user</param>
    /// <param name="authenticator">The authenticator used to hash the new password</param>
    public void UpdatePassword(User user, Password password, string newPassword, Authenticator authenticator) {
        (byte[] hash, byte[] salt) newPasswordHash = authenticator.HashPassword(newPassword);
        password = new Password(user.Id, newPasswordHash.hash, newPasswordHash.salt);
    }

}