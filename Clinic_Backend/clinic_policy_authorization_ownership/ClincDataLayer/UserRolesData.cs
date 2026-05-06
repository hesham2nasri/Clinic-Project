using SharedLayer.DTOs.UserRoles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace UserRolesDataLayer
{

    public static class UserRolesData
    {
        static string _cs = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static int AddUserRole(AddUserRoleDTO dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_AssignUserRole", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", dto.UserID);
            cmd.Parameters.AddWithValue("@RoleID", dto.RoleID);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }



        public static bool DeleteUserRole(int userId, int roleId)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_DeleteUserRole", conn); // call the new SP
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@RoleID", roleId);

            conn.Open();
            int rowsAffected = (int)cmd.ExecuteScalar();
            return (rowsAffected == 1);
        }


        public static List<UserRoleDTO> GetRolesByUser(int userId)
        {
            var list = new List<UserRoleDTO>();
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetRolesOfUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new UserRoleDTO
                {
                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                    RoleID = reader.GetInt32(reader.GetOrdinal("RoleID")),
                    RoleName = reader.GetString(reader.GetOrdinal("RoleName"))
                });
            }
            return list;
        }

        public static List<UserRoleDTO> GetAllUserRoles()
        {
            var list = new List<UserRoleDTO>();
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_GetAllUserRoles", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new UserRoleDTO
                {
                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                    RoleID = reader.GetInt32(reader.GetOrdinal("RoleID")),
                    RoleName = reader["RoleName"] as string
                });
            }
            return list;
        }
    }
}
