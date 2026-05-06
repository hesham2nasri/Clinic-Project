using System.Security.Cryptography;

namespace ClincBusinessLayer.Security;

public static class PasswordHasher
{
    public static void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt)
    {
        using var hmac = new HMACSHA512();

        passwordSalt = Convert.ToBase64String(hmac.Key);

        var hashBytes = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        passwordHash = Convert.ToBase64String(hashBytes);
    }

    public static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        var saltBytes = Convert.FromBase64String(storedSalt);

        using var hmac = new HMACSHA512(saltBytes);

        var computedHashBytes = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        var computedHash = Convert.ToBase64String(computedHashBytes);

        return computedHash == storedHash;
    }
}