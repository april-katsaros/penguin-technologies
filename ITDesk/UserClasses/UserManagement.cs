using ITDesk.DatabaseClasses;

namespace ITDesk.UserClasses;
/// <summary>
/// Author: April Katsaros and Tin Tran
/// This represents actions a user may want to do to update account information 
/// </summary>
public class UserManagement {
    private ITDeskContext _context;

    /// <summary>
    /// Constructor for UserManagement class
    /// </summary>
    /// <param name="context">The context of the database</param>
    public UserManagement(ITDeskContext context) {
        _context = context;
    }

    /// <summary>
    /// Returns user with the given id or null
    /// </summary>
    /// <param name="id">user's id</param>
    /// <exception cref="ArgumentException">Thrown if the user does not exist</exception>
    /// <returns>User object</returns>
    public User? GetUserById(string id) {
        User? user = _context.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) {
            throw new ArgumentException($"User with id {id} does not exist");
        }
        return user;
    }

    /// <summary>
    /// Returns user with the given username
    /// </summary>
    /// <param name="username">username</param>
    /// <exception cref="ArgumentException">Thrown if the user does not exist</exception>
    /// <returns>User object</returns>
    public User? GetUserByUsername(string username) {
        User? user = _context.Users.FirstOrDefault(u => u.Username == username);
        if (user == null) {
            throw new ArgumentException($"User with the username {username} does not exist");
        }
        return user;
    }

    /// <summary>
    /// Gets the password for the user with the given id
    /// </summary>
    /// <param name="id">User id</param>
    /// <exception cref="ArgumentException">Thrown if the password of that user does not exist</exception>
    /// <returns>Password</returns>
    public Password? GetPassword(string id) {
        Password? password = _context.Passwords.FirstOrDefault(p => p.UserId == id);
        if (password == null) {
            Console.WriteLine($"Password with the id {id} does not exist");
        }
        return password;
    }

    /// <summary>
    /// Searches Users property for a user with input username, returns true if the username is available and false if it's not
    /// </summary>
    /// <param name="username">That will be searched</param>
    /// <returns>True if the username is available, false if the username is already in use</returns>
    public bool FindUniqueUsername(string username) => _context.Users.FirstOrDefault(u => u.Username == username) == null;

    /// <summary>
    /// Adds a new user to the database
    /// </summary>
    /// <param name="user">user object</param>
    public void AddNewUser(User user) {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    /// <summary>
    /// Adds a new password to the database
    /// </summary>
    /// <param name="password">password object</param>
    public void AddNewPassword(Password password) {
        _context.Passwords.Add(password);
        _context.SaveChanges();
    }

    /// <summary>
    /// Checks if user is registered and returns true if updated successfully, returns false if not
    /// </summary>
    /// <param name="user">user object</param>
    /// <param name="property">property to be updated</param>
    /// <param name="value">value to update property to</param>
    /// <returns>updated successfully or unsuccessfully</returns>
    public bool ValidateUpdate(User user, string property, string value) {
        if (GetUserById(user.Id) != null) {
            try {
                UpdateProperty(user, property, value);
                _context.SaveChanges();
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
    /// <param name="user">The user that is being deleted</param>
    /// <param name="password">The password that the user has to supply to delete their account</param>
    public void DeleteUser(User user, Password password) {
        _context.Passwords.Remove(password);
        _context.Users.Remove(user);
        _context.SaveChanges();
    }

    /// <summary>
    /// Finds the next user id
    /// </summary>
    /// <param name="userType">The user type that needs to be checked</param>
    /// <returns>The next available user id</returns>
    public string FindNextUserId(string userType) {
        int sameTypeCount = 0;
        foreach(User u in _context.Users.ToList()) {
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
        Password oldPassword = _context.Passwords.FirstOrDefault(p => p.UserId == userId);
        if(_context.Users.FirstOrDefault(u => u.Id == userId) == null || oldPassword == null) {
            throw new ArgumentException("User or Password does not exist.");
        }
        oldPassword = newPassword;
        _context.SaveChanges();
    }

}