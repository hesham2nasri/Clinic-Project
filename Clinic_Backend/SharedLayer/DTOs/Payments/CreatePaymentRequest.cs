using System;

namespace SharedLayer.DTOs.Payments
{
    public class CreatePaymentRequest
    {
        public int AppointmentID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
    }
}
