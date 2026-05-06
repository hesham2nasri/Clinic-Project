using SharedLayer.DTOs.Patients;
using System.Data;
using System.Data.SqlClient;



namespace PatientDataAccessLayer
{

    public class PatientData
    {
        
        static string _connectionString = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        // GET ALL
        public static List<PatientDTO> GetAllPatients()
        {
            var list = new List<PatientDTO>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_GetAllPatients", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PatientDTO(
                    reader.GetInt32(reader.GetOrdinal("PatientID")),
                    reader.GetInt32(reader.GetOrdinal("UserID")),
                    reader.GetString(reader.GetOrdinal("FirstName")),
                    reader.GetString(reader.GetOrdinal("LastName")),
                    reader["Gender"] as string,
                    reader["DateOfBirth"] as DateTime?,
                    reader["Phone"] as string
                ));
            }

            return list;
        }

        public static PatientDTO GetPatientById(int patientId)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_GetpatientById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PatientID", patientId);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new PatientDTO
                        (
                            reader.GetInt32(reader.GetOrdinal("PatientID")),
                            reader.GetInt32(reader.GetOrdinal("UserID")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName")),
                            reader.GetString(reader.GetOrdinal("Gender")),
                            reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                            reader.GetString(reader.GetOrdinal("Phone"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }


        public static int AddNewPatient(CreatePatientRequest dto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_AddNewPatients", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", dto.UserId);
            cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
            cmd.Parameters.AddWithValue("@LastName", dto.LastName);
            cmd.Parameters.AddWithValue("@Gender", (object?)dto.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfBirth", (object?)dto.DateOfBirth ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)dto.Phone ?? DBNull.Value);

            // OUTPUT parameter
            var outputId = new SqlParameter("@NewPatientsID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);

            conn.Open();
            cmd.ExecuteNonQuery();

            return (int)outputId.Value;
        }


        // UPDATE
        public static bool UpdatePatient(UpdatePatientDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_UpdatePatient", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientID", dto.PatientId);
            cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
            cmd.Parameters.AddWithValue("@LastName", dto.LastName);
            cmd.Parameters.AddWithValue("@Gender", (object?)dto.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfBirth", (object?)dto.DateOfBirth ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)dto.Phone ?? DBNull.Value);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        // DELETE Patient
        public static bool DeletePatient(int patientId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_DeletePatient", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientID", patientId);

            conn.Open();

            int rowsAffected = (int)cmd.ExecuteScalar();
            return (rowsAffected == 1);

        }
    }
}
