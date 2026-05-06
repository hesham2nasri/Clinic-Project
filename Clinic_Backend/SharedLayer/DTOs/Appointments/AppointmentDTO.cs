using System;

namespace SharedLayer.DTOs.Appointments
{
    public class AppointmentDTO
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } // Scheduled, Cancelled, Completed
    }
}
