namespace SharedLayer.DTOs.Users
{
    public class ChangePasswordDTO
    {
        public int UserId { get; set; }
        public string NewPasswordHash { get; set; }
        public string NewPasswordSalt { get; set; }
    }
}
