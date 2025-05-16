using System.ComponentModel.DataAnnotations;

namespace ITDesk.UserClasses;

/// <summary>
/// Author: Tin Tran
/// Class that holds password information for a user, used for parsing to and from json
/// </summary>
public class Password {
    
    [MaxLength(45)]
    public string Id {get; set;}
    [MaxLength(5)]
    public string UserId { get; set; }
    [Required] 
    public User User { get; set; } = null!;

    [Required]
    public byte[] Hash { get; set; } = null!;
    [Required]
    public byte[] Salt { get; set; } = null!;

    /// <summary>
    /// Constructor for the password class
    /// </summary>
    /// <param name="userId">The id of the user associated to the password</param>
    /// <param name="hash">The generated hash</param>
    /// <param name="salt">The generated salt</param>
    public Password(string userId, byte[] hash, byte[] salt) {
        Id = $"Password_{Guid.NewGuid()}";
        this.UserId = userId;
        this.Hash = hash;
        this.Salt = salt;
    }

    /// <summary>
    /// Default constructor needed for EF
    /// </summary>
    public Password() { }

    /// <summary>
    /// Returns the string representation of the password object
    /// </summary>
    /// <returns>String representation of password</returns>
    public override string ToString() {
        return $"UserId: {this.UserId}, Hash: {Convert.ToBase64String(this.Hash)}, Salt: {Convert.ToBase64String(this.Salt)}";
    }

}