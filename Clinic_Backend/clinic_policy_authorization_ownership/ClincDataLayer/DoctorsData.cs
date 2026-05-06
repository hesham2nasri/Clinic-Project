using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLayer.DTOs.Doctors;
using SharedLayer.DTOs.Doctors;


namespace DoctoDataLayer
{

        public static class DoctorData
        {
            static string _cs = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

            public static int AddNewDoctor(CreateDoctorRequest dto)
            {
                using var conn = new SqlConnection(_cs);
                using var cmd = new SqlCommand("SP_AddNewDoctor", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserID", dto.UserId);
                cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
                cmd.Parameters.AddWithValue("@LastName", dto.LastName);
                cmd.Parameters.AddWithValue("@Gender", (object?)dto.Gender ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateOfBirth", (object?)dto.DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Specialization", (object?)dto.Specialization ?? DBNull.Value);

                var outId = new SqlParameter("@NewDoctorID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outId);

                conn.Open();
                cmd.ExecuteNonQuery();

                return (int)outId.Value;
            }

            public static bool UpdateDoctor(UpdateDoctorDTO dto)
            {
                using var conn = new SqlConnection(_cs);
                using var cmd = new SqlCommand("SP_UpdateDoctor", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DoctorID", dto.DoctorId);
                cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
                cmd.Parameters.AddWithValue("@LastName", dto.LastName);
                cmd.Parameters.AddWithValue("@Gender", dto.Gender);
                cmd.Parameters.AddWithValue("@DateOfBirth", (object?)dto.DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Specialization", dto.Specialization);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }

            // GET ALL
            public static List<DoctorDTO> GetAllDoctors()
            {
                var list = new List<DoctorDTO>();

                using var conn = new SqlConnection(_cs);
                using var cmd = new SqlCommand("SP_GetAllDoctors", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new DoctorDTO(
                        reader.GetInt32(reader.GetOrdinal("DoctorID")),
                        reader.GetInt32(reader.GetOrdinal("UserID")),
                        reader.GetString(reader.GetOrdinal("FirstName")),
                        reader.GetString(reader.GetOrdinal("LastName")),
                        reader.GetString(reader.GetOrdinal("Gender")),
                        reader.GetDateTime(reader.GetOrdinal("DateofBirth")),
                        reader.GetString(reader.GetOrdinal("Specialization"))
                    ));
                }

                return list;
            }

            // GET BY ID


            public static DoctorDTO GetDoctorById(int doctorId)
            {
                using var conn = new SqlConnection(_cs);
                using var cmd = new SqlCommand("SP_GetDoctorById", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DoctorID", doctorId);

                conn.Open();

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    return null;

                return new DoctorDTO
                (
                    reader.GetInt32(reader.GetOrdinal("DoctorID")),
                    reader.GetInt32(reader.GetOrdinal("UserID")),
                    reader.GetString(reader.GetOrdinal("FirstName")),
                    reader.GetString(reader.GetOrdinal("LastName")),
                    reader["Gender"] as string,
                    reader["DateOfBirth"] as DateTime?,
                    reader["Specialization"] as string
                );
            }


            public static bool DeleteDoctor(int id)
            {
                using var conn = new SqlConnection(_cs);
                using var cmd = new SqlCommand("SP_DeleteDoctor", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DoctorID", id);

                conn.Open();
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

}
