using SharedLayer.DTOs.Auth;
using SharedLayer.DTOs.Users;
using UserDataLayer;

namespace UserBusinessLayer
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public List<string> Roles { get; set; } = new();

        public User()
        {
        }

        public User(LoginUserDataDTO dto)
        {
            UserId = dto.UserId;
            Username = dto.Username;
            Email = dto.Email;
            PasswordHash = dto.PasswordHash;
            PasswordSalt = dto.PasswordSalt;
            IsActive = dto.IsActive;
            Roles = dto.Roles;
        }

        public User(UserDTO dto)
        {
            UserId = dto.UserId;
            Username = dto.Username;
            Email = dto.Email;
            IsActive = dto.IsActive;
        }

        public static int Register(CreateUserDTO dto)
        {
            return UserData.AddUser(dto);
        }

        public static LoginUserDataDTO? GetUserForLogin(string usernameOrEmail)
        {
            return UserData.GetUserForLogin(usernameOrEmail);
        }

        public static AuthenticatedUserDTO? GetAuthenticatedUserById(int userId)
        {
            return UserData.GetAuthenticatedUserById(userId);
        }

        public static List<string> GetUserRoles(int userId)
        {
            return UserData.GetUserRoles(userId);
        }

        public static List<UserDTO> GetAllUsers()
        {
            return UserData.GetAllUsers();
        }

        public static UserDTO? GetUserById(int id)
        {
            return UserData.GetUserById(id);
        }

        public static bool UpdateUser(UpdateUserDTO dto)
        {
            return UserData.UpdateUser(dto);
        }

        public static bool DeleteUser(int id)
        {
            return UserData.DeleteUser(id);
        }

        public static bool ChangePassword(ChangePasswordDTO dto)
        {
            return UserData.ChangePassword(dto);
        }
    }
}