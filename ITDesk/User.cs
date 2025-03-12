namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This abstract class holds information for a user, which can either be an admin, client or employee 
/// </summary>
public abstract class User {

    private string _username;
    private byte[] _hash;
    private string _firstName;
    private string _lastName;

    private string Name => _firstName + " " _lastName
    private string _dateOfBirth;
    private int _age;
    // Use dateOfBirth to calculate age in expression body
    private int Age {get; set;}
    private string _description;
    private bool _isActive;
    
}