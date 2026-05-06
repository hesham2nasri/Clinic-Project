using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SharedLayer.DTOs.Prescriptions;

namespace PrescriptionDataDataLayer
{

    public static class PrescriptionData
    {
        private static string _cs = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

    

        /* ================= GET BY ID ================= */
        public static PrescriptionDTO GetPrescriptionByID(int id)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetPrescriptionByID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PrescriptionID", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new PrescriptionDTO
            {
                PrescriptionID = reader.GetInt32(reader.GetOrdinal("PrescriptionID")),
                MedicalRecordID = reader.GetInt32(reader.GetOrdinal("MedicalRecordID")),
                MedicationName = reader["MedicationName"] as string,
                Dosage = reader["Dosage"] as string,
                Frequency = reader["Frequency"] as string,
                StartDate = reader["StartDate"] as DateTime?,
                EndDate = reader["EndDate"] as DateTime?,
                SpecialInstructions = reader["SpecialInstructions"] as string
            };
        }

        /* ================= GET ALL ================= */
        public static List<PrescriptionDTO> GetAll()
        {
            var list = new List<PrescriptionDTO>();
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetAllPrescriptions", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PrescriptionDTO
                {
                    PrescriptionID = reader.GetInt32(reader.GetOrdinal("PrescriptionID")),
                    MedicalRecordID = reader.GetInt32(reader.GetOrdinal("MedicalRecordID")),
                    MedicationName = reader["MedicationName"] as string,
                    Dosage = reader["Dosage"] as string,
                    Frequency = reader["Frequency"] as string,
                    StartDate = reader["StartDate"] as DateTime?,
                    EndDate = reader["EndDate"] as DateTime?,
                    SpecialInstructions = reader["SpecialInstructions"] as string
                });
            }
            return list;
        }

        public static int AddPrescription(CreatePrescriptionRequest dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_CreatePrescription", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int)
                .Value = dto.MedicalRecordID;

            cmd.Parameters.Add("@MedicationName", SqlDbType.NVarChar, 150)
                .Value = dto.MedicationName;

            cmd.Parameters.Add("@Dosage", SqlDbType.NVarChar, 100)
                .Value = (object?)dto.Dosage ?? DBNull.Value;

            cmd.Parameters.Add("@Frequency", SqlDbType.NVarChar, 100)
                .Value = (object?)dto.Frequency ?? DBNull.Value;

            cmd.Parameters.Add("@StartDate", SqlDbType.Date)
                .Value = (object?)dto.StartDate ?? DBNull.Value;

            cmd.Parameters.Add("@EndDate", SqlDbType.Date)
                .Value = (object?)dto.EndDate ?? DBNull.Value;

            cmd.Parameters.Add("@SpecialInstructions", SqlDbType.NVarChar, 500)
                .Value = (object?)dto.SpecialInstructions ?? DBNull.Value;

            conn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar());
        }


        public static bool UpdatePrescription(UpdatePrescriptionRequest dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_UpdatePrescription", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = dto.PrescriptionID;

            cmd.Parameters.Add("@MedicationName", SqlDbType.NVarChar, 150)
                .Value = (object?)dto.MedicationName ?? DBNull.Value;

            cmd.Parameters.Add("@Dosage", SqlDbType.NVarChar, 100)
                .Value = (object?)dto.Dosage ?? DBNull.Value;

            cmd.Parameters.Add("@Frequency", SqlDbType.NVarChar, 100)
                .Value = (object?)dto.Frequency ?? DBNull.Value;

            cmd.Parameters.Add("@StartDate", SqlDbType.Date)
                .Value = (object?)dto.StartDate ?? DBNull.Value;

            cmd.Parameters.Add("@EndDate", SqlDbType.Date)
                .Value = (object?)dto.EndDate ?? DBNull.Value;

            cmd.Parameters.Add("@SpecialInstructions", SqlDbType.NVarChar, 500)
                .Value = (object?)dto.SpecialInstructions ?? DBNull.Value;

            conn.Open();

            int rowsAffected = Convert.ToInt32(cmd.ExecuteScalar());

            return rowsAffected > 0;
        }


    }
}
