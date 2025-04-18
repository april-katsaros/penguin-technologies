namespace ITDesk.UserClasses;
/// <summary>
/// Author: April Katsaros
/// This class represents a client and extends User
/// </summary>
public class Client : User {
    public List<Review> Reviews { get; } = new();

    /// <summary>
    /// Client constructor which takes in all necessary information to make an instance of the object
    /// </summary>
    /// <param name="id">user's unique id</param>
    /// <param name="username">user's username</param>
    /// <param name="firstName">user's first name</param>
    /// <param name="lastName">user's last name</param>
    /// <param name="dateOfBirth">user's date of birth which will be used to calculate their age</param>
    /// <param name="description">short description of the user</param>
    public Client(string id, string username, string firstName, string lastName, string pronouns, DateTime dateOfBirth, string? description) : base($"Client_{Guid.NewGuid()}", username, firstName, lastName, pronouns, dateOfBirth, description) {
    }

    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public Client(){}

}