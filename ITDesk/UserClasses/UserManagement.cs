namespace ITDesk.UserClasses;
/// <summary>
/// Author: April Katsaros and Tin Tran
/// This represents actions a user may want to do to update account information 
/// </summary>
public class UserManagement {
    public readonly List<User> Users;
    public readonly List<Password> Passwords;

    /// <summary>
    /// Constructor for UserManagement class
    /// </summary>
    /// <param name="users">The users that will be managed</param>
    /// <param name="passwords">The passwords that will be managed</param>
    public UserManagement(List<User> users, List<Password> passwords) {
        Users = users;
        Passwords = passwords;
    }

    /// <summary>
    /// Returns user with the given id or null if no user is found
    /// </summary>
    /// <param name="id">user's id</param>
    public User? GetUserById(string id) {
        User? user = Users.Find(@user => @user.Id == id);
        if (user == null) {
            throw new ArgumentException($"User with id {id} does not exist");
        }
        return user;
    }

    /// <summary>
    /// Returns user with the given username or null if no user is found
    /// </summary>
    /// <param name="id">username</param>
    public User? GetUserByUsername(string username) {
        User? user = Users.Find(user => user.Username == username);
        if (user == null) {
            Console.WriteLine($"User with the username {username} does not exist");
        }
        return user;
    }

    /// <summary>
    /// Gets the password for the user with the given id or null if no password is found
    /// </summary>
    /// <param name="id">User id</param>
    /// <returns>Password</returns>
    public Password? GetPassword(string id) {
        Password? password = Passwords.Find(password => password.UserId == id);
        if (password == null) {
            Console.WriteLine($"Password with the id {id} does not exist");
        }
        return password;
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
    /// Adds input password to Passwords List
    /// </summary>
    /// <param name="password">password object</param>
    public void AddNewPassword(Password password) {
        Passwords.Add(password);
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
            catch (Exception e) {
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
                throw new ArgumentException($"Property {property} not found");
        }
    }

    /// <summary>
    /// This method allows a user to delete their account which requires them to correctly supply their password to ensure it's them
    /// </summary>
    public void DeleteUser(User user) {
        Users.Remove(user);
        DeletePassword(user);
    }
        

    /// <summary>
    /// Removes the password from a given user
    /// </summary>
    /// <param name="user">The user whose password will be removed from the passwords list</param>
    public void DeletePassword(User user) {
        Passwords.Remove(Passwords.Find(password => password.UserId == user.Id));
    }

    /// <summary>
    /// Finds the next user id
    /// </summary>
    /// <param name="userType">The user type that needs to be checked</param>
    /// <returns>The next available user id</returns>
    public string FindNextUserId(string userType) {
        int sameTypeCount = 0;
        foreach(User u in Users) {
            if(u.GetType().Name == userType) sameTypeCount++;
        }
        // Formats the string to UX00Z format, where X is the user type and Z is the number of users+1 
        return string.Format("U{0}{1:D3}" , userType[0], sameTypeCount+1);
    }

    /// <summary>
    /// Updates a pre-existing password
    /// </summary>
    /// <param name="userId">The userId that the password belongs to</param>
    /// <param name="newPassword">The updated password</param>
    /// <exception cref="ArgumentException">Thrown if the user or the password is not stored in the Users or Passwords list</exception>
    public void UpdatePassword(string userId, Password newPassword) {
        Password oldPassword = Passwords.Find(password => password.UserId == userId);
        if(Users.Find(userCheck => userCheck.Id == userId) == null || oldPassword == null) {
            throw new ArgumentException("User or Password does not exist.");
        }
        Passwords[Passwords.IndexOf(oldPassword)] = newPassword;
    }

}