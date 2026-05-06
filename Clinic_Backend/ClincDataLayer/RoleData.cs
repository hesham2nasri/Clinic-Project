using SharedLayer.DTOs.Roles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoleDataLayer
{

    public class RoleData
    {
        static string _connectionString =
            "Server=localhost\\SQLEXPRESS;Database=clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static List<RoleDTO> GetAllRoles()
        {
            var roles = new List<RoleDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SP_GetAllRoles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new RoleDTO(
                            reader.GetInt32(reader.GetOrdinal("RoleID")),
                            reader.GetString(reader.GetOrdinal("RoleName"))
                        ));
                    }
                }
            }

            return roles;
        }

        public static RoleDTO GetRoleById(int roleId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SP_GetRoleById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RoleID", roleId);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new RoleDTO(
                            reader.GetInt32(reader.GetOrdinal("RoleID")),
                            reader.GetString(reader.GetOrdinal("RoleName"))
                        );
                    }
                }
            }

            return null;
        }



        public static int AddRole(RoleDTO role)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SP_AddNewRole", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RoleName", role.Name);

                var outputParam = new SqlParameter("@NewRoleID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(outputParam);

                conn.Open();
                cmd.ExecuteNonQuery();

                return (int)outputParam.Value;
            }
        }


        public static bool DeleteRole(int roleId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SP_DeleteRole", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RoleID", roleId);

                conn.Open();

                int rows = (int)cmd.ExecuteScalar();
                return rows == 1;
            }
        }
    }

}
