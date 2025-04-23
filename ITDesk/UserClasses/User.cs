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
    [StringLength(15, MinimumLength = 3)]
    public string Username {get; set;}
    private string _firstName;
    [MinLength(1)]
    public string FirstName {
        get => _firstName;
        set {
            if (value.Trim().Length < 1) throw new ArgumentOutOfRangeException("First name cannot be empty");
            _firstName = value.Trim();
            _context.SaveChanges();
        }
    }
    private string _lastName;
    [MinLength(1)]
    public string LastName {
        get => _lastName;
        set {
            if (value.Trim().Length < 1) throw new ArgumentOutOfRangeException("Last name cannot be empty");
            _lastName = value.Trim();
            _context.SaveChanges();
        }
    }
    public string Name => _firstName + " " + _lastName;
    private string _pronouns;
    [MinLength(1)]
    public string Pronouns {
        get => _pronouns;
        set {
            if (value.Trim().Length < 1) throw new ArgumentOutOfRangeException("Pronouns cannot be empty");
            _pronouns = value.Trim();
            _context.SaveChanges();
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
            if (value?.Length > 150) throw new ArgumentOutOfRangeException("Description cannot exceed 150 characters!");
            _description = value?.Trim();
            _context.SaveChanges();
        }
    }

    protected ITDeskContext _context;
    
    /// <summary>
    /// User constructor which takes necessary information to create an instance of the object
    /// </summary>
    /// <param name="context">The context of the database</param>
    /// <param name="username">user's username</param>
    /// <param name="firstName">user's first name</param>
    /// <param name="lastName">user's last name</param>
    /// <param name="dateOfBirth">user's date of birth which will be used to calculate their age</param>
    /// <param name="description">short description of the user</param>
    public User(ITDeskContext context, string id, string username, string firstName, string lastName, string pronouns, DateTime dateOfBirth, string? description) {
        _context = context;
        Id = id;
        Username = username;
        FirstName = firstName;
        LastName = lastName;
        Pronouns = pronouns;
        _dateOfBirth = new DateTimeOffset(dateOfBirth, TimeSpan.Zero);
        Description = description;
    }

    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public User(){}

    public override string ToString() {
        string userString = $"{Username}, {Name} ({Pronouns})";
        if (Description?.Length > 0) {
            userString += $" - {Description}";
        }
        return userString;
    }
}