using System;

namespace SharedLayer.DTOs.Appointments
{
    public class UpdateAppointmentRequest
    {
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } // Only allow Scheduled -> Cancelled
    }
}
