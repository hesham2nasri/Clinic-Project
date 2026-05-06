using System.ComponentModel.DataAnnotations;

namespace SharedLayer.DTOs.Auth
{
    public class RefreshTokenRequestDTO
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
