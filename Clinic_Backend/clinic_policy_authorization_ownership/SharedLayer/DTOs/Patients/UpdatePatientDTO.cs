using System;

namespace SharedLayer.DTOs.Patients
{
    public class UpdatePatientDTO
    {
        public int PatientId { get; set; }   // REQUIRED
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; }
    }
}
