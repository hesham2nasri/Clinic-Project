using PatientBusinessLayer;
using SharedLayer.DTOs.Patients;
using PaymentBusinessLayer;
using SharedLayer.DTOs.Payments;
using System;
using SharedLayer.DTOs.Payments;
using PaymenttDataAccessLayer;


namespace PaymentBusinessLayer
{
    public class Payment
    {
        public enum enMode { AddNew, Update }
        public enMode Mode = enMode.AddNew;

        public int PaymentID { get; set; }
        public int AppointmentID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }

        // ================= Readonly DTO Property =================
        public PaymentDTO PaymentDTO
        {
            get
            {
                return new PaymentDTO
                {
                    PaymentID = this.PaymentID,
                    AppointmentID = this.AppointmentID,
                    PaymentDate = this.PaymentDate,
                    Amount = this.Amount,
                    PaymentMethod = this.PaymentMethod
                };
            }
        }

        // ================= Create DTO (for Add) =================
        private CreatePaymentRequest CreateDTO
        {
            get
            {
                return new CreatePaymentRequest
                {
                    AppointmentID = this.AppointmentID,
                    PaymentDate = this.PaymentDate,
                    Amount = this.Amount,
                    PaymentMethod = this.PaymentMethod
                };
            }
        }

        // ================= Update DTO (for Update) =================
        private UpdatePaymentRequest UpdateDTO
        {
            get
            {
                return new UpdatePaymentRequest
                {
                    PaymentID = this.PaymentID,
                    AppointmentID = this.AppointmentID,
                    PaymentDate = this.PaymentDate,
                    Amount = this.Amount,
                    PaymentMethod = this.PaymentMethod
                };
            }
        }

        private bool _AddNew()
        {
            PaymentID = PaymentData.AddPayment(CreateDTO);
            return PaymentID > 0;
        }

        private bool _Update()
        {
            return PaymentData.UpdatePayment(UpdateDTO);
        }

        // ================= Save Method =================
        public bool Save()
        {
            // Business rule: Amount must be > 0
            if (Amount <= 0)
                return false;
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }
            return false;
        }

        
        
        // ================= Find by ID =================
        public static Payment Find(int id)
        {
            var dto = PaymentData.GetPaymentByID(id);
            if (dto == null) return null;

            return new Payment
            {
                PaymentID = dto.PaymentID,
                AppointmentID = dto.AppointmentID,
                PaymentDate = dto.PaymentDate,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                Mode = enMode.Update
            };
        }

        // ================= Get All =================
        public static List<PaymentDTO> GetAll()
        {
            return PaymentData.GetAllPayments();
        }

        public static bool Delete(int Paymentid)
        {
            return PaymentData.DeletePayment(Paymentid);
        }
    }
}
