using System;

namespace SharedLayer.DTOs.Doctors
{
    public class DoctorDTO
    {
        public DoctorDTO(int doctorId, int userId, string firstName, string lastName,
                         string gender, DateTime? dateOfBirth, string specialization)
        {
            DoctorId = doctorId;
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
            DateOfBirth = dateOfBirth;
            Specialization = specialization;
        }

        public int DoctorId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Specialization { get; set; }
    }
}
