using System.Data;
using System.Data.SqlClient;
using SharedLayer.DTOs.Auth;
using SharedLayer.DTOs.Users;

namespace UserDataLayer
{
    public class UserData
    {
        static string _connectionString =
            "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static List<UserDTO> GetAllUsers()
        {
            var list = new List<UserDTO>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_GetAllUsers", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new UserDTO(
                    reader.GetInt32(reader.GetOrdinal("UserID")),
                    reader.GetString(reader.GetOrdinal("Username")),
                    reader.GetString(reader.GetOrdinal("Email")),
                    reader.GetBoolean(reader.GetOrdinal("IsActive"))
                ));
            }

            return list;
        }

        public static UserDTO? GetUserById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_GetUserById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new UserDTO(
                    reader.GetInt32(reader.GetOrdinal("UserID")),
                    reader.GetString(reader.GetOrdinal("Username")),
                    reader.GetString(reader.GetOrdinal("Email")),
                    reader.GetBoolean(reader.GetOrdinal("IsActive"))
                );
            }

            return null;
        }

        public static int AddUser(CreateUserDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_AddNewUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", dto.Username);
            cmd.Parameters.AddWithValue("@Email", dto.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", dto.PasswordHash);
            cmd.Parameters.AddWithValue("@PasswordSalt", dto.PasswordSalt);
            cmd.Parameters.AddWithValue("@IsActive", dto.IsActive);

            var outputIdParam = new SqlParameter("@NewUserID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(outputIdParam);

            conn.Open();
            cmd.ExecuteNonQuery();

            return Convert.ToInt32(outputIdParam.Value);
        }

        public static bool UpdateUser(UpdateUserDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_UpdateUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", dto.UserId);
            cmd.Parameters.AddWithValue("@Username", dto.Username);
            cmd.Parameters.AddWithValue("@Email", dto.Email);
            cmd.Parameters.AddWithValue("@IsActive", dto.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool DeleteUser(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_DeleteUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", id);

            conn.Open();

            var result = cmd.ExecuteScalar();

            if (result == null)
                return false;

            return Convert.ToInt32(result) == 1;
        }

        public static LoginUserDataDTO? GetUserForLogin(string usernameOrEmail)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                SELECT TOP 1
                    UserID,
                    Username,
                    Email,
                    PasswordHash,
                    PasswordSalt,
                    IsActive
                FROM Users
                WHERE Username = @UsernameOrEmail
                   OR Email = @UsernameOrEmail", conn);

            cmd.Parameters.AddWithValue("@UsernameOrEmail", usernameOrEmail);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            LoginUserDataDTO? user = null;

            if (reader.Read())
            {
                user = new LoginUserDataDTO
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("UserID")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                    PasswordSalt = reader.GetString(reader.GetOrdinal("PasswordSalt")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
            }

            reader.Close();

            if (user != null)
                user.Roles = GetUserRoles(user.UserId, conn);

            return user;
        }

        public static AuthenticatedUserDTO? GetAuthenticatedUserById(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                SELECT TOP 1
                    UserID,
                    Username,
                    Email,
                    IsActive
                FROM Users
                WHERE UserID = @UserID", conn);

            cmd.Parameters.AddWithValue("@UserID", userId);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            AuthenticatedUserDTO? user = null;

            if (reader.Read())
            {
                user = new AuthenticatedUserDTO
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("UserID")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
            }

            reader.Close();

            if (user != null)
                user.Roles = GetUserRoles(user.UserId, conn);

            return user;
        }

        public static List<string> GetUserRoles(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            return GetUserRoles(userId, conn);
        }

        private static List<string> GetUserRoles(int userId, SqlConnection conn)
        {
            var roles = new List<string>();

            using var cmd = new SqlCommand(@"
                SELECT r.RoleName
                FROM UserRoles ur
                INNER JOIN Roles r ON r.RoleID = ur.RoleID
                WHERE ur.UserID = @UserID", conn);

            cmd.Parameters.AddWithValue("@UserID", userId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                roles.Add(reader.GetString(reader.GetOrdinal("RoleName")));

            return roles;
        }

        public static bool ChangePassword(ChangePasswordDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_ChangeUserPassword", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", dto.UserId);
            cmd.Parameters.AddWithValue("@PasswordHash", dto.NewPasswordHash);
            cmd.Parameters.AddWithValue("@PasswordSalt", dto.NewPasswordSalt);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}