using System.ComponentModel.DataAnnotations;

namespace SharedLayer.DTOs.Auth
{
    public class LoginRequestDTO
    {
        [Required]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
