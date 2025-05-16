using System.ComponentModel.DataAnnotations;
using ITDesk.DatabaseClasses;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace ITDesk.UserClasses;

/// <summary>
/// Author: April Katsaros
/// This abstract class holds information for a user, which can either be an admin, client or employee 
/// </summary>
public abstract class User {
    
    [MaxLength(5)]
    public string Id { get; set; }
    private string _username;
    [StringLength(15, MinimumLength = 3)]
    public string Username {
        get => _username;
        set {
            if (value.Trim().Length < 1) throw new ArgumentException("Username cannot be empty");
            if (value.Trim().Length > 15 || value.Trim().Length < 3) throw new ArgumentException("Username must be between 3 and 15 characters");
            _username = value.Trim();
        }
    }
    private string _firstName;
    [MinLength(1)]
    public string FirstName {
        get => _firstName;
        set {
            if (value.Trim().Length < 1) throw new ArgumentException("First name cannot be empty");
            _firstName = value.Trim();
        }
    }
    private string _lastName;
    [MinLength(1)]
    public string LastName {
        get => _lastName;
        set {
            if (value.Trim().Length < 1) throw new ArgumentException("Last name cannot be empty");
            _lastName = value.Trim();
        }
    }
    public string Name => _firstName + " " + _lastName;
    private string _pronouns;
    [MinLength(1)]
    public string Pronouns {
        get => _pronouns;
        set {
            if (value.Trim().Length < 1) throw new ArgumentException("Pronouns cannot be empty");
            _pronouns = value.Trim();
        }
    }
    
    private readonly DateTimeOffset _dateOfBirth;
    public DateTimeOffset DateOfBirth => _dateOfBirth;
    [Required]
    public Password Password { get; set; } = null!;
    private int _age;
    public int Age {
        get {
            // Reference: https://learn.microsoft.com/en-us/answers/questions/1661051/how-to-calculate-years-from-two-different-date-in
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;
            TimeSpan timeSpan = currentDate - _dateOfBirth;
            DateTime age = DateTime.MinValue + timeSpan;
            _age = age.Year - 1;
            return _age;
        }
    }
    private string? _description;
    [MaxLength(150)]
    public string? Description {
        get => _description;
        set {
            if (value?.Length > 150) throw new ArgumentException("Description cannot exceed 150 characters!");
            _description = value?.Trim();
        }
    }

    /// <summary>
    /// User constructor which takes necessary information to create an instance of the object
    /// </summary>
    /// <param name="username">user's username</param>
    /// <param name="firstName">user's first name</param>
    /// <param name="lastName">user's last name</param>
    /// <param name="dateOfBirth">user's date of birth which will be used to calculate their age</param>
    /// <param name="description">short description of the user</param>
    public User(string id, string username, string firstName, string lastName, string pronouns, DateTime dateOfBirth, string? description) {
        Id = id;
        Username = username;
        FirstName = firstName;
        LastName = lastName;
        Pronouns = pronouns;
        _dateOfBirth = new DateTimeOffset(dateOfBirth, TimeSpan.Zero);
        Description = description;
    }

    /// <summary>
    /// Empty constructor that is used for EF
    /// </summary>
    public User(){}

    /// <summary>
    /// Returns the string representation of the user
    /// </summary>
    /// <returns>The string representation of the user</returns>
    public override string ToString()
    {
        string userString = $"{Username}, {Name} ({Pronouns})";
        if (Description?.Length > 0)
        {
            userString += $" - {Description}";
        }
        return userString;
    }
}