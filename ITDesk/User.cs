[assembly: InternalsVisibleTo("UserTest")] // gives UserTest access to private fields within this class

namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This abstract class holds information for a user, which can either be an admin, client or employee 
/// </summary>
public abstract class User {
    private readonly int _id;
    private readonly string _username;
    public string Username => _username;
    private byte[] _hash;
    private string _firstName;
    private string _lastName;
    private string Name => _firstName + " " + _lastName;
    private string _dateOfBirth;
    private int _age;
    // Use dateOfBirth to calculate age in expression body
    private int Age {get; set;}
    private string _description;
    public string Description {
        get => _description;
        set {
            if (value.Length > 150) {
                throw new ArgumentOutOfRangeException("Description cannot exceed 150 characters!");
            }
            _description = value;
        }
    }
    public bool IsActive {get; set;}
    
    /// <summary>
    /// User constructor which takes necessary information to create an instance of the object
    /// </summary>
    /// <param name="username">user's username</param>
    /// <param name="firstName">user's first name</param>
    /// <param name="lastName">user's last name</param>
    /// <param name="dateOfBirth">user's date of birth which will be used to calculate their age</param>
    /// <param name="description">short description of the user</param>
    public User(int id, string username, string firstName, string lastName, string dateOfBirth, string description) {
        _id = id;
        _username = username;
        _firstName = firstName;
        _lastName = lastName;
        _dateOfBirth = dateOfBirth;
        _description = description;
    }

    public override string ToString() {
        return $"{Username} ({Name}) - {Description}";
    }
}