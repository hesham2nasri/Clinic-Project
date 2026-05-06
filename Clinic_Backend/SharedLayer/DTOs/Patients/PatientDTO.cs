using System;

namespace SharedLayer.DTOs.Patients
{
    public class PatientDTO
    {
        public PatientDTO(int patientId, int userId, string firstName, string lastName,
                          string gender, DateTime? dateOfBirth, string phone)
        {
            PatientId = patientId;
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
            DateOfBirth = dateOfBirth;
            Phone = phone;
        }

        public int PatientId { get; set; }
        public int UserId { get; set; }   // FK (read-only)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; }
    }
}
