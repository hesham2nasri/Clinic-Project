using System;

namespace SharedLayer.DTOs.MedicalRecords
{
    public class MedicalRecordDetailsDTO
    {
        public int MedicalRecordID { get; set; }
        public int AppointmentID { get; set; }
        public string VisitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string AdditionalNotes { get; set; }
        public int PatientID { get; set; }
        public string PatientName { get; set; }
        public int DoctorID { get; set; }
        public string DoctorName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentStatus { get; set; }
    }
}
