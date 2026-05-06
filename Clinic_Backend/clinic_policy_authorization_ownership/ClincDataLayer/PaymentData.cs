using SharedLayer.DTOs.Payments;
using SharedLayer.DTOs.Patients;
using System.Data;
using System.Data.SqlClient;
using SharedLayer.DTOs.Payments;


namespace PaymenttDataAccessLayer
{

    public static class PaymentData
    {
        private static string _cs = "Server=localhost\\SQLEXPRESS;Database=Clinc;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";

        // CREATE PAYMENT
        public static int AddPayment(CreatePaymentRequest dto)
        {
            if (dto.Amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.");

            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_CreatePayment", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = dto.AppointmentID;
            cmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime2).Value = dto.PaymentDate;
            cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = dto.Amount;
            cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = (object?)dto.PaymentMethod ?? DBNull.Value;

            // OUTPUT parameter
            var outputId = new SqlParameter("@NewPaymentID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);

            conn.Open();
            cmd.ExecuteNonQuery();

            return (int)outputId.Value;
        }

        // UPDATE PAYMENT
        // UPDATE
        public static bool UpdatePayment(UpdatePaymentRequest dto)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_UpdatePayment", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = dto.PaymentID;
            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = (object?)dto.AppointmentID ?? DBNull.Value;
            cmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime2).Value = (object?)dto.PaymentDate ?? DBNull.Value;
            cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = (object?)dto.Amount ?? DBNull.Value;
            cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = (object?)dto.PaymentMethod ?? DBNull.Value;

            conn.Open();

            // ✅ Read returned RowsAffected from SP
            int rowsAffected = Convert.ToInt32(cmd.ExecuteScalar());
            return rowsAffected > 0;
        }


        // DELETE PAYMENT
        public static bool DeletePayment(int paymentid)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_DeletePayment", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@paymentid", paymentid);

            conn.Open();

            int rowsAffected = (int)cmd.ExecuteScalar();
            return (rowsAffected == 1);

        }

        // GET BY ID
        public static PaymentDTO GetPaymentByID(int id)
        {
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetPaymentByID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = id;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new PaymentDTO
            {
                PaymentID = reader.GetInt32(reader.GetOrdinal("PaymentID")),
                AppointmentID = reader.GetInt32(reader.GetOrdinal("AppointmentID")),
                PaymentDate = reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                PaymentMethod = reader["PaymentMethod"] as string
            };
        }

        // GET ALL
        public static List<PaymentDTO> GetAllPayments()
        {
            var list = new List<PaymentDTO>();
            using var conn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetAllPayments", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PaymentDTO
                {
                    PaymentID = reader.GetInt32(reader.GetOrdinal("PaymentID")),
                    AppointmentID = reader.GetInt32(reader.GetOrdinal("AppointmentID")),
                    PaymentDate = reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    PaymentMethod = reader["PaymentMethod"] as string
                });
            }
            return list;
        }
    }

}