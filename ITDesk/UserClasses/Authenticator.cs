using System.Security.Cryptography;
using ITDesk.UserClasses;

namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class that handles password authentication for users
/// reference: https://code-maze.com/csharp-hashing-salting-passwords-best-practices/
/// </summary>
public class Authenticator {
    private const int KEY_SIZE = 64;
    private const int ITERATIONS = 350000;
    private HashAlgorithmName hashAlgorithm = HashAlgorithmName.SHA512;
    
    /// <summary>
    /// Hashes a password using PBKDF2 and generates a random salt
    /// </summary>
    /// <param name="password">The password that will be hashed</param>
    /// <returns>The hashed password and the generated salt</returns>
    public (byte[], byte[]) HashPassword(string password) {
        byte[] salt = RandomNumberGenerator.GetBytes(KEY_SIZE);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            ITERATIONS,
            hashAlgorithm,
            KEY_SIZE
        );
        return (hash, salt);
    }

    /// <summary>
    /// Verifies a password against a hash and salt
    /// </summary>
    /// <param name="passwordToCheck">The input password</param>
    /// <param name="passwordChecked">The hash and salt of the password that will be checked</param>
    /// <returns>True if the passwords match, false if they do not</returns>
    public bool VerifyPassword(string passwordToCheck, Password passwordChecked) {
        var hashToCompare = Rfc2898DeriveBytes.Pbkdf2(passwordToCheck, passwordChecked.Salt, ITERATIONS, hashAlgorithm, KEY_SIZE);
        return CryptographicOperations.FixedTimeEquals(hashToCompare, passwordChecked.Hash);
    }

}