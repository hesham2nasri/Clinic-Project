namespace SharedLayer.DTOs.MedicalRecords
{
    public class MedicalRecordDTO
    {
        public int MedicalRecordID { get; set; }
        public int AppointmentID { get; set; }
        public string VisitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string AdditionalNotes { get; set; }
    }
}
