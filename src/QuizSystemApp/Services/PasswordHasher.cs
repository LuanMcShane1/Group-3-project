using System.Security.Cryptography;

namespace QuizSystemApp.Services;

/// <summary>
/// Salted PBKDF2 hashing. A stolen hash can't be reversed, and the random salt
/// means two people with the same password get different hashes.
/// </summary>
public static class PasswordHasher
{
    private const int SaltBytes = 16;
    private const int HashBytes = 32;
    private const int Iterations = 600_000; // OWASP's minimum for PBKDF2-HMAC-SHA256

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltBytes);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(Derive(password, salt))}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('.');
        var expected = Convert.FromBase64String(parts[1]);
        var actual = Derive(password, Convert.FromBase64String(parts[0]));

        // Takes the same time wherever the first difference is, so timing gives nothing away
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static byte[] Derive(string password, byte[] salt)
        => Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashBytes);
}
