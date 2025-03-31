using System.Security.Cryptography;
using System.Text;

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
    /// <param name="password">The input password</param>
    /// <param name="hash">The original hash</param>
    /// <param name="salt">The original salt</param>
    /// <returns>True if the passwords match, false if they do not</returns>
    public bool VerifyPassword(string password, byte[] hash, byte[] salt) {
        var hashToCompare = Rfc2898DeriveBytes.Pbkdf2(password, salt, ITERATIONS, hashAlgorithm, KEY_SIZE);
        return CryptographicOperations.FixedTimeEquals(hashToCompare, hash);
    }

}
