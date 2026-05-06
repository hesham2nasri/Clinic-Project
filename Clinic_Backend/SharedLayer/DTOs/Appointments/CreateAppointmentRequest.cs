using System;

namespace SharedLayer.DTOs.Appointments
{
    public class CreateAppointmentRequest
    {
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}
