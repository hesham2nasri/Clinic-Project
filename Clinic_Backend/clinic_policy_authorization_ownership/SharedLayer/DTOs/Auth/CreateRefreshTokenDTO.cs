namespace SharedLayer.DTOs.Auth
{
    public class CreateRefreshTokenDTO
    {
        public int UserId { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
