using SharedLayer.DTOs.MedicalRecords;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecordDataDataLayer
{

    public static class MedicalRecordData
    {
        private static string _cs = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        /* ================= ADD ================= */
        public static int AddMedicalRecord(CreateMedicalRecordRequest dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_CreateMedicalRecord", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AppointmentID", dto.AppointmentID);
            cmd.Parameters.AddWithValue("@VisitDescription", dto.VisitDescription ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Diagnosis", dto.Diagnosis ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@AdditionalNotes", dto.AdditionalNotes ?? (object)DBNull.Value);

            var output = new SqlParameter("@NewMedicalRecordID", SqlDbType.Int)
            { Direction = ParameterDirection.Output };

            cmd.Parameters.Add(output);
            conn.Open();
            cmd.ExecuteNonQuery();

            return (int)output.Value;
        }

        /* ================= GET BY ID ================= */
        public static MedicalRecordDTO GetMedicalRecordByID(int id)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetMedicalRecordByID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicalRecordID", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new MedicalRecordDTO
            {
                MedicalRecordID = reader.GetInt32(reader.GetOrdinal("MedicalRecordID")),
                AppointmentID = reader.GetInt32(reader.GetOrdinal("AppointmentID")),           
                VisitDescription = reader["VisitDescription"] as string,
                Diagnosis = reader["Diagnosis"] as string,
                AdditionalNotes = reader["AdditionalNotes"] as string
            };
        }




        /* ================= GET BY APPOINTMENT ================= */
        public static MedicalRecordDTO GetByAppointmentID(int appointmentID)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetMedicalRecordByAppointmentID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new MedicalRecordDTO
            {
                MedicalRecordID = reader.GetInt32(reader.GetOrdinal("MedicalRecordID")),
                AppointmentID = reader.GetInt32(reader.GetOrdinal("AppointmentID")),             
                VisitDescription = reader["VisitDescription"] as string,
                Diagnosis = reader["Diagnosis"] as string,
                AdditionalNotes = reader["AdditionalNotes"] as string
            };
        }

        /* ================= GET ALL ================= */
        public static List<MedicalRecordDTO> GetAll()
        {
            var list = new List<MedicalRecordDTO>();
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SP_GetAllMedicalRecords", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MedicalRecordDTO
                {
                    MedicalRecordID = reader.GetInt32(reader.GetOrdinal("MedicalRecordID")),
                    AppointmentID = reader.GetInt32(reader.GetOrdinal("AppointmentID")),
                    VisitDescription = reader.GetString(reader.GetOrdinal("VisitDescription")),
                    Diagnosis = reader.GetString(reader.GetOrdinal("Diagnosis")),
                    AdditionalNotes = reader.GetString(reader.GetOrdinal("AdditionalNotes"))                                 
                   
                  
                });
            }
            return list;
        }

        /* ================= UPDATE ================= */
        public static bool UpdateMedicalRecord(UpdateMedicalRecordRequest dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_UpdateMedicalRecord", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MedicalRecordID", dto.MedicalRecordID);
            cmd.Parameters.AddWithValue("@VisitDescription", dto.VisitDescription ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Diagnosis", dto.Diagnosis ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@AdditionalNotes", dto.AdditionalNotes ?? (object)DBNull.Value);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
