using DoctoBusinessLayer;
using SharedLayer.DTOs.Doctors;
using SharedLayer.DTOs.Patients;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoctoDataLayer;

namespace DoctoBusinessLayer
{
    public class Doctor
    {
        public enum enMode { AddNew, Update }
        public enMode Mode = enMode.AddNew;

        public int DoctorId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Specialization { get; set; }

        public DoctorDTO DoctorDTO
        {
            get
            {
                return new DoctorDTO(
                    this.DoctorId,
                    this.UserId,
                    this.FirstName,
                    this.LastName,
                    this.Gender,
                    this.DateOfBirth,
                    this.Specialization
                );
            }
        }

        /* ===================== CREATE REQUEST ===================== */

        public class CreateDoctorRequest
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

            public string Specialization { get; set; }
        }

        /* ===================== CREATE DTO (Insert only) ===================== */

        private global::SharedLayer.DTOs.Doctors.CreateDoctorRequest CreateDTO
        {
            get
            {
                return new global::SharedLayer.DTOs.Doctors.CreateDoctorRequest
                {
                    UserId = this.UserId,
                    FirstName = this.FirstName,
                    LastName = this.LastName,
                    Gender = this.Gender,
                    DateOfBirth = this.DateOfBirth,
                    Specialization = this.Specialization
                };
            }
        }

        /* ===================== UPDATE DTO (Update only) ===================== */

        private UpdateDoctorDTO UpdateDTO
        {
            get
            {
                return new UpdateDoctorDTO
                {
                    DoctorId = this.DoctorId,
                    FirstName = this.FirstName,
                    LastName = this.LastName,
                    Gender = this.Gender,
                    DateOfBirth = this.DateOfBirth,
                    Specialization = this.Specialization
                };
            }
        }

        /* ===================== CONSTRUCTORS ===================== */

        public Doctor(DoctorDTO dto, enMode mode = enMode.Update)
        {
            DoctorId = dto.DoctorId;
            UserId = dto.UserId;
            FirstName = dto.FirstName;
            LastName = dto.LastName;
            Gender = dto.Gender;
            DateOfBirth = dto.DateOfBirth;
            Specialization = dto.Specialization;

            Mode = mode;
        }

        public Doctor() { }

        public static Doctor Find(int doctorId)
        {
            var dto = DoctorData.GetDoctorById(doctorId);
            return dto == null ? null : new Doctor(dto);
        }

        public static List<DoctorDTO> GetAllDoctors()
        {
            return DoctorData.GetAllDoctors();
        }
        private bool _AddNew()
        {
            DoctorId = DoctorData.AddNewDoctor(new global::SharedLayer.DTOs.Doctors.CreateDoctorRequest
            {
                UserId = UserId,
                FirstName = FirstName,
                LastName = LastName,
                Gender = Gender,
                DateOfBirth = DateOfBirth,
                Specialization = Specialization
            });
            return DoctorId > 0;
        }

        private bool _Update()
        {
            return DoctorData.UpdateDoctor(new UpdateDoctorDTO
            {
                DoctorId = DoctorId,
                FirstName = FirstName,
                LastName = LastName,
                Gender = Gender,
                DateOfBirth = DateOfBirth,
                Specialization = Specialization
            });
        }

        public bool Save()
        {
            return Mode == enMode.AddNew ? _AddNew() : _Update();
        }


        public static bool Delete(int doctoid)
        {
            return DoctorData.DeleteDoctor(doctoid);
        }
    }

}
