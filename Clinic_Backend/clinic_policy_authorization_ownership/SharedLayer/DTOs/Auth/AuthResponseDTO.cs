namespace SharedLayer.DTOs.Auth
{
    public class AuthResponseDTO
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAt { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiresAt { get; set; }
        public AuthenticatedUserDTO User { get; set; } = new AuthenticatedUserDTO();

        // Kept for compatibility with previous code/Postman tests.
        public string Token
        {
            get => AccessToken;
            set => AccessToken = value;
        }

        public DateTime ExpiresAt
        {
            get => AccessTokenExpiresAt;
            set => AccessTokenExpiresAt = value;
        }
    }
}
