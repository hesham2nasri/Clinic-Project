namespace SharedLayer.DTOs.Users
{
    public class UserDTO
    {
        public UserDTO(int userId, string username, string email, bool isActive)
        {
            UserId = userId;
            Username = username;
            Email = email;
            IsActive = isActive;
        }

        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}
