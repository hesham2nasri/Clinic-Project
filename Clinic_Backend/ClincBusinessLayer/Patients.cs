using PatientBusinessLayer;
using PatientDataAccessLayer;
using SharedLayer.DTOs.Patients;
using System.ComponentModel.DataAnnotations;


namespace PatientBusinessLayer
{
    public class Patient
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;



        public int PatientId { get; set; }
        public int UserId { get; set; }   // only used in CREATE

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; }


        public Patient(PatientDTO dto, enMode mode = enMode.Update)
        {
            PatientId = dto.PatientId;
            UserId = dto.UserId;
            FirstName = dto.FirstName;
            LastName = dto.LastName;
            Gender = dto.Gender;
            DateOfBirth = dto.DateOfBirth;
            Phone = dto.Phone;

            Mode = mode;
        }

        public Patient() { }

        /* ===================== DTO MAPPINGS ===================== */

        // Read DTO (Get / Return to API)
        public PatientDTO PatientDTO
        {
            get
            {
                return new PatientDTO(
                    this.PatientId,
                    this.UserId,
                    this.FirstName,
                    this.LastName,
                    this.Gender,
                    this.DateOfBirth,
                    this.Phone
                );
            }
        }

        public class CreatePatientRequest
        {
            [Required]
            public int UserId { get; set; }

            [Required]
            public string FirstName { get; set; }

            [Required]
            public string LastName { get; set; }

            [Required]
            public string Gender { get; set; }

            public DateTime? DateOfBirth { get; set; }

            [Required, Phone]
            public string Phone { get; set; }
        }


        // Create DTO (used ONLY for insert)
        private global::SharedLayer.DTOs.Patients.CreatePatientRequest CreateDTO
        {
            get
            {
                return new global::SharedLayer.DTOs.Patients.CreatePatientRequest
                {
                    UserId = this.UserId,
                    FirstName = this.FirstName,
                    LastName = this.LastName,
                    Gender = this.Gender,
                    DateOfBirth = this.DateOfBirth,
                    Phone = this.Phone
                };
            }
        }

        // Update DTO (used ONLY for update)
        private UpdatePatientDTO UpdateDTO
        {
            get
            {
                return new UpdatePatientDTO
                {
                    PatientId = this.PatientId,
                    FirstName = this.FirstName,
                    LastName = this.LastName,
                    Gender = this.Gender,
                    DateOfBirth = this.DateOfBirth,
                    Phone = this.Phone
                };
            }
        }

        /* ===================== CONSTRUCTOR ===================== */


        /* ===================== DATA OPERATIONS ===================== */

        private bool _AddNew()
        {
            PatientId = PatientData.AddNewPatient(CreateDTO);
            return PatientId > 0;
        }

        private bool _Update()
        {
            return PatientData.UpdatePatient(UpdateDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }
            return false;
        }

        /* ===================== STATIC METHODS ===================== */

        public static Patient Find(int patientId)
        {
            var dto = PatientData.GetPatientById(patientId);
            return dto == null ? null : new Patient(dto);
        }

        public static List<PatientDTO> GetAllPatients()
        {
            return PatientData.GetAllPatients();
        }

        public static bool Delete(int patientId)
        {
            return PatientData.DeletePatient(patientId);
        }
    }
}
