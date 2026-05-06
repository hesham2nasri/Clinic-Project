using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLayer.DTOs.Appointments;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AppointmentsBusinessLayer;
using AppointmentsDataLayer;


namespace AppointmentsBusinessLayer
{
    
    namespace AppointmentBusinessLayer
    {
        public class Appointment
        {
            public enum enMode { AddNew = 0, Update = 1 }
            public enMode Mode = enMode.AddNew;

            public int AppointmentID { get; set; }
            public int PatientID { get; set; }
            public int DoctorID { get; set; }
            public DateTime AppointmentDate { get; set; }
            public string Status { get; set; } = "Scheduled"; // default

            /* ===================== DTO MAPPINGS ===================== */

            public AppointmentDTO DTO
            {
                get
                {
                    return new AppointmentDTO
                    {
                        AppointmentID = this.AppointmentID,
                        PatientID = this.PatientID,
                        DoctorID = this.DoctorID,
                        AppointmentDate = this.AppointmentDate,
                        Status = this.Status
                    };
                }
            }

            public class CreateAppointmentRequest
            {
                [Required]
                public int PatientID { get; set; }

                [Required]
                public int DoctorID { get; set; }

                [Required]
                public DateTime AppointmentDate { get; set; }
            }

            public class UpdateAppointmentRequest
            {
                [Required]
                public DateTime AppointmentDate { get; set; }

                [Required]
                public string Status { get; set; }
            }

            /* ===================== CREATE / UPDATE DTO MAPPINGS ===================== */

            private global::SharedLayer.DTOs.Appointments.CreateAppointmentRequest CreateDTO
            {
                get
                {
                    return new global::SharedLayer.DTOs.Appointments.CreateAppointmentRequest
                    {
                        PatientID = this.PatientID,
                        DoctorID = this.DoctorID,
                        AppointmentDate = this.AppointmentDate
                    };
                }
            }

            private global::SharedLayer.DTOs.Appointments.UpdateAppointmentRequest UpdateDTO
            {
                get
                {
                    return new global::SharedLayer.DTOs.Appointments.UpdateAppointmentRequest
                    {
                        AppointmentDate = this.AppointmentDate,
                        Status = this.Status
                    };
                }
            }

            /* ===================== CONSTRUCTORS ===================== */

            public Appointment(AppointmentDTO dto, enMode mode = enMode.Update)
            {
                AppointmentID = dto.AppointmentID;
                PatientID = dto.PatientID;
                DoctorID = dto.DoctorID;
                AppointmentDate = dto.AppointmentDate;
                Status = dto.Status;

                Mode = mode;
            }

            public Appointment() { }

            /* ===================== DATA OPERATIONS ===================== */

            private bool _AddNew()
            {
                AppointmentID = AppointmentData.AddAppointment(CreateDTO);
                return AppointmentID > 0;
            }

            private bool _Update()
            {
                return AppointmentData.UpdateAppointment(AppointmentID, UpdateDTO);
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

            public static Appointment Find(int id)
            {
                var dto = AppointmentData.GetAppointmentById(id);
                return dto == null ? null : new Appointment(dto);
            }

          

            public static List<AppointmentDTO> GetAll()
            {
                return AppointmentData.GetAllAppointments();
            }

            public static List<AppointmentDetailsDTO> GetDoctorAppointments(int doctorId)
            {
                if (doctorId < 1) return new();
                return AppointmentData.GetAppointmentsByDoctorId(doctorId);
            }

            public static List<AppointmentDetailsDTO> GetPatientAppointments(int patientId)
            {
                if (patientId < 1) return new();
                return AppointmentData.GetAppointmentsByPatientId(patientId);
            }

            public static bool Cancel(int id)
            {
                var appointment = Find(id);
                if (appointment == null) return false;

                // business rules
                if (appointment.Status == "Cancelled")
                    return false;

                if (appointment.Status == "Completed")
                    return false;

                return AppointmentData.CancelAppointment(id);
            }

            public static bool Complete(int id)
            {
                var appointment = Find(id);
                if (appointment == null) return false;

                // business rules
                if (appointment.Status != "Scheduled")
                    return false;

                // optional: ensure date reached
                if (appointment.AppointmentDate > DateTime.Now)
                    return false;

                return AppointmentData.CompleteAppointment(id);
            }

        }
    }

}
