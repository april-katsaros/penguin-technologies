using ITDesk.DatabaseClasses;

namespace ITDesk.UserClasses;
/// <summary>
/// Author: April Katsaros
/// This class represents an admin and extends User
/// </summary>
public class Admin : User {

/// <summary>
/// Admin constructor which takes in all necessary information to make an instance of the object
/// </summary>
/// <param name="context">The context of the database</param>
/// <param name="id">user's unique id</param>
/// <param name="username">user's username</param>
/// <param name="firstName">user's first name</param>
/// <param name="lastName">user's last name</param>
/// <param name="dateOfBirth">user's date of birth which will be used to calculate their age</param>
/// <param name="description">short description of the user</param>
    public Admin(ITDeskContext context, string id, string username, string firstName, string lastName, string pronouns, DateTime dateOfBirth, string? description) : base(context, id, username, firstName, lastName, pronouns, dateOfBirth, description) {}

    /// <summary>
    /// Empty constructor
    /// </summary>
    public Admin(){}

}