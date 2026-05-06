using System;

namespace SharedLayer.DTOs.Appointments
{
    public class AppointmentDetailsDTO
    {
        public int AppointmentID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; }
        public int PatientID { get; set; }
        public string PatientFullName { get; set; }
        public int DoctorID { get; set; }
        public string DoctorFullName { get; set; }
        public string Specialization { get; set; }
    }
}
