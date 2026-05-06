using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLayer.DTOs.Appointments;

namespace AppointmentsDataLayer
{

    public static class AppointmentData
    {
        private static string _cs = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";


        public static List<AppointmentDetailsDTO> GetAppointmentsByDoctorId(int doctorId)
        {
            var list = new List<AppointmentDetailsDTO>();

            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_GetAppointmentsByDoctorId_Details", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DoctorID", doctorId);

            conn.Open();
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new AppointmentDetailsDTO
                {
                    AppointmentID = r.GetInt32(0),
                    AppointmentDate = r.GetDateTime(1),
                    Status = r.GetString(2),

                    PatientID = r.GetInt32(3),
                    PatientFullName = r.GetString(4),

                    DoctorID = r.GetInt32(5),
                    DoctorFullName = r.GetString(6),
                    Specialization = r.GetString(7)
                });
            }

            return list;
        }

        public static List<AppointmentDetailsDTO> GetAppointmentsByPatientId(int patientId)
        {
            var list = new List<AppointmentDetailsDTO>();

            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_GetAppointmentsByPatientId_Details", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientID", patientId);

            conn.Open();
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new AppointmentDetailsDTO
                {
                    AppointmentID = r.GetInt32(0),
                    AppointmentDate = r.GetDateTime(1),
                    Status = r.GetString(2),

                    PatientID = r.GetInt32(3),
                    PatientFullName = r.GetString(4),

                    DoctorID = r.GetInt32(5),
                    DoctorFullName = r.GetString(6),
                    Specialization = r.GetString(7)
                });
            }

            return list;
        }

        public static int AddAppointment(CreateAppointmentRequest dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_AddAppointment", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientID", dto.PatientID);
            cmd.Parameters.AddWithValue("@DoctorID", dto.DoctorID);
            cmd.Parameters.AddWithValue("@AppointmentDate", dto.AppointmentDate);

            var outputId = new SqlParameter("@NewAppointmentID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);

            conn.Open();
            cmd.ExecuteNonQuery();

            return (int)outputId.Value;
        }


        public static bool UpdateAppointment(int id, UpdateAppointmentRequest dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_UpdateAppointment", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AppointmentID", id);
            cmd.Parameters.AddWithValue("@AppointmentDate", dto.AppointmentDate);
           

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static AppointmentDTO GetAppointmentById(int id)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_GetAppointmentById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentID", id);

            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new AppointmentDTO
            {
                AppointmentID = r.GetInt32(r.GetOrdinal("AppointmentID")),
                PatientID = r.GetInt32(r.GetOrdinal("PatientID")),
                DoctorID = r.GetInt32(r.GetOrdinal("DoctorID")),
                AppointmentDate = r.GetDateTime(r.GetOrdinal("AppointmentDate")),
                Status = r.GetString(r.GetOrdinal("Status"))
            };
        }

        public static List<AppointmentDTO> GetAllAppointments()
        {
            var list = new List<AppointmentDTO>();
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_GetAllAppointments", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new AppointmentDTO
                {
                    AppointmentID = r.GetInt32(r.GetOrdinal("AppointmentID")),
                    PatientID = r.GetInt32(r.GetOrdinal("PatientID")),
                    DoctorID = r.GetInt32(r.GetOrdinal("DoctorID")),
                    AppointmentDate = r.GetDateTime(r.GetOrdinal("AppointmentDate")),
                    Status = r.GetString(r.GetOrdinal("Status"))
                });
            }
            return list;
        }


        public static List<AppointmentDTO> GetAllAppointmentsToDoctor()
        {
            var list = new List<AppointmentDTO>();
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_GetAllAppointments", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new AppointmentDTO
                {
                    AppointmentID = r.GetInt32(r.GetOrdinal("AppointmentID")),
                    PatientID = r.GetInt32(r.GetOrdinal("PatientID")),
                    DoctorID = r.GetInt32(r.GetOrdinal("DoctorID")),
                    AppointmentDate = r.GetDateTime(r.GetOrdinal("AppointmentDate")),
                    Status = r.GetString(r.GetOrdinal("Status"))
                });
            }
            return list;
        }

        public static bool CancelAppointment(int id)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_CancelAppointment", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentID", id);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool CompleteAppointment(int id)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_CompleteAppointment", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentID", id);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }

}
