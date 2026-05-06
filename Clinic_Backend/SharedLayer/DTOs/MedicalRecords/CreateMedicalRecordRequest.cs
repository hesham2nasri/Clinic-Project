namespace SharedLayer.DTOs.MedicalRecords
{
    public class CreateMedicalRecordRequest
    {
        public int AppointmentID { get; set; }
        public string VisitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string AdditionalNotes { get; set; }
    }
}
