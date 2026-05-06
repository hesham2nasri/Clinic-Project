using DoctoBusinessLayer;
using SharedLayer.DTOs.MedicalRecords;
using PatientBusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLayer.DTOs.MedicalRecords;
using MedicalRecordDataDataLayer;

namespace MedicalRecordBusinessLayer
{
    public class MedicalRecord
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int MedicalRecordID { get; set; }
        public int AppointmentID { get; set; }

        public string VisitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string AdditionalNotes { get; set; }


        /* ================= DTO ================= */

      
        /* ================= CONSTRUCTORS ================= */

        public MedicalRecord(MedicalRecordDTO dto)
        {
            MedicalRecordID = dto.MedicalRecordID;
            AppointmentID = dto.AppointmentID;

            
            VisitDescription = dto.VisitDescription;
            Diagnosis = dto.Diagnosis;
            AdditionalNotes = dto.AdditionalNotes;

            Mode = enMode.Update;
        }

        private CreateMedicalRecordRequest CreateDTO
        {
            get
            {
                return new CreateMedicalRecordRequest
                {
                    AppointmentID = this.AppointmentID,
                    VisitDescription = this.VisitDescription,
                    Diagnosis = this.Diagnosis,
                    AdditionalNotes = this.AdditionalNotes
                };
            }
        }


        private UpdateMedicalRecordRequest UpdateDTO
        {
            get
            {
                return new UpdateMedicalRecordRequest
                {
                    MedicalRecordID = this.MedicalRecordID,
                    VisitDescription = this.VisitDescription,
                    Diagnosis = this.Diagnosis,
                    AdditionalNotes = this.AdditionalNotes
                };
            }
        }




        public MedicalRecord() { }

        /* ================= SAVE ================= */

        private bool _AddNew()
        {
            MedicalRecordID = MedicalRecordData.AddMedicalRecord(CreateDTO);
            return MedicalRecordID > 0;
        }

        private bool _Update()
        {
            return MedicalRecordData.UpdateMedicalRecord(UpdateDTO);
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

        /* ================= STATIC METHODS ================= */
        public static MedicalRecord Find(int id)
        {
            var dto = MedicalRecordData.GetMedicalRecordByID(id);
            return dto == null ? null : new MedicalRecord(dto);
        }


        public static MedicalRecord FindByAppointment(int appointmentID)
        {
            var dto = MedicalRecordData.GetByAppointmentID(appointmentID);
            return dto == null ? null : new MedicalRecord(dto);
        }

        public static List<MedicalRecordDTO> GetAll()
        {
            return MedicalRecordData.GetAll();
        }
    }
}
