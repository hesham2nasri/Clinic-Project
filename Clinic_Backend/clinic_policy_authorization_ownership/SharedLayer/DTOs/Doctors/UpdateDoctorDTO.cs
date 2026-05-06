using System;

namespace SharedLayer.DTOs.Doctors
{
    public class UpdateDoctorDTO
    {
        public int DoctorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Specialization { get; set; }
    }
}
