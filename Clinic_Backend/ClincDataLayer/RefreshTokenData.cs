using System;
using System.Data.SqlClient;
using SharedLayer.DTOs.Auth;

namespace AuthDataLayer
{
    public class RefreshTokenData
    {
        static string _connectionString = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static int AddRefreshToken(CreateRefreshTokenDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                INSERT INTO RefreshTokens (UserID, TokenHash, ExpiresAt, IsRevoked)
                VALUES (@UserID, @TokenHash, @ExpiresAt, 0);
                SELECT SCOPE_IDENTITY();", conn);

            cmd.Parameters.AddWithValue("@UserID", dto.UserId);
            cmd.Parameters.AddWithValue("@TokenHash", dto.TokenHash);
            cmd.Parameters.AddWithValue("@ExpiresAt", dto.ExpiresAt);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static RefreshTokenDTO GetByTokenHash(string tokenHash)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                SELECT RefreshTokenID, UserID, TokenHash, ExpiresAt, RevokedAt, IsRevoked
                FROM RefreshTokens
                WHERE TokenHash = @TokenHash", conn);

            cmd.Parameters.AddWithValue("@TokenHash", tokenHash);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new RefreshTokenDTO
                {
                    RefreshTokenId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    TokenHash = reader.GetString(2),
                    ExpiresAt = reader.GetDateTime(3),
                    RevokedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    IsRevoked = reader.GetBoolean(5)
                };
            }

            return null;
        }

        public static bool RevokeRefreshToken(string tokenHash)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                UPDATE RefreshTokens
                SET IsRevoked = 1, RevokedAt = GETDATE()
                WHERE TokenHash = @TokenHash AND IsRevoked = 0", conn);

            cmd.Parameters.AddWithValue("@TokenHash", tokenHash);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool RevokeAllUserRefreshTokens(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                UPDATE RefreshTokens
                SET IsRevoked = 1, RevokedAt = GETDATE()
                WHERE UserID = @UserID AND IsRevoked = 0", conn);

            cmd.Parameters.AddWithValue("@UserID", userId);

            conn.Open();
            cmd.ExecuteNonQuery();
            return true;
        }
    }
}
