namespace SharedLayer.DTOs.Users
{
    public class UpdateUserDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}
