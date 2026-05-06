using System.Security.Cryptography;
using System.Text;
using AuthDataLayer;
using SharedLayer.DTOs.Auth;
using UserBusinessLayer;

namespace AuthBusinessLayer
{
    public class RefreshToken
    {
        public const int DefaultExpiryDays = 7;

        public static string GenerateRawToken()
        {
            byte[] randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        public static string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(token);
            byte[] hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public static (string RawToken, DateTime ExpiresAt) CreateForUser(int userId)
        {
            string rawToken = GenerateRawToken();
            string tokenHash = HashToken(rawToken);
            DateTime expiresAt = DateTime.UtcNow.AddDays(DefaultExpiryDays);

            RefreshTokenData.AddRefreshToken(new CreateRefreshTokenDTO
            {
                UserId = userId,
                TokenHash = tokenHash,
                ExpiresAt = expiresAt
            });

            return (rawToken, expiresAt);
        }

        public static AuthenticatedUserDTO? ValidateAndRotate(
      string rawRefreshToken,
      out string newRawRefreshToken,
      out DateTime newRefreshTokenExpiresAt)
        {
            newRawRefreshToken = string.Empty;
            newRefreshTokenExpiresAt = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(rawRefreshToken))
                return null;

            string tokenHash = HashToken(rawRefreshToken);
            var storedToken = RefreshTokenData.GetByTokenHash(tokenHash);

            if (storedToken == null || storedToken.IsRevoked || storedToken.ExpiresAt <= DateTime.UtcNow)
                return null;

            var userDto = User.GetAuthenticatedUserById(storedToken.UserId);

            if (userDto == null || !userDto.IsActive)
                return null;

            RefreshTokenData.RevokeRefreshToken(tokenHash);

            var newToken = CreateForUser(userDto.UserId);

            newRawRefreshToken = newToken.RawToken;
            newRefreshTokenExpiresAt = newToken.ExpiresAt;

            return userDto;
        }
        public static bool Revoke(string rawRefreshToken)
        {
            if (string.IsNullOrWhiteSpace(rawRefreshToken))
                return false;

            return RefreshTokenData.RevokeRefreshToken(HashToken(rawRefreshToken));
        }

        public static bool RevokeAllForUser(int userId)
        {
            return RefreshTokenData.RevokeAllUserRefreshTokens(userId);
        }
    }
}
