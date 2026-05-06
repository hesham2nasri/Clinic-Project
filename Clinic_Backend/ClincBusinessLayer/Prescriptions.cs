using PrescriptionDataDataLayer;
using SharedLayer.DTOs.Prescriptions;
using SharedLayer.DTOs.Prescriptions;
using System.Collections.Generic;

namespace PrescriptionBusinessLayer
{
    public class Prescription
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int PrescriptionID { get; set; }
        public int MedicalRecordID { get; set; }
        public string MedicationName { get; set; }
        public string Dosage { get; set; }
        public string Frequency { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string SpecialInstructions { get; set; }

        public Prescription() { }

        public Prescription(PrescriptionDTO dto)
        {
            PrescriptionID = dto.PrescriptionID;
            MedicalRecordID = dto.MedicalRecordID;
            MedicationName = dto.MedicationName;
            Dosage = dto.Dosage;
            Frequency = dto.Frequency;
            StartDate = dto.StartDate;
            EndDate = dto.EndDate;
            SpecialInstructions = dto.SpecialInstructions;

            Mode = enMode.Update;
        }

        private CreatePrescriptionRequest CreateDTO => new CreatePrescriptionRequest
        {
            MedicalRecordID = this.MedicalRecordID,
            MedicationName = this.MedicationName,
            Dosage = this.Dosage,
            Frequency = this.Frequency,
            StartDate = this.StartDate,
            EndDate = this.EndDate,
            SpecialInstructions = this.SpecialInstructions
        };

        private UpdatePrescriptionRequest UpdateDTO => new UpdatePrescriptionRequest
        {
            PrescriptionID = this.PrescriptionID,
            MedicationName = this.MedicationName,
            Dosage = this.Dosage,
            Frequency = this.Frequency,
            StartDate = this.StartDate,
            EndDate = this.EndDate,
            SpecialInstructions = this.SpecialInstructions
        };

       

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    PrescriptionID = PrescriptionData.AddPrescription(
                        new CreatePrescriptionRequest
                        {
                            MedicalRecordID = this.MedicalRecordID,
                            MedicationName = this.MedicationName,
                            Dosage = this.Dosage,
                            Frequency = this.Frequency,
                            StartDate = this.StartDate,
                            EndDate = this.EndDate,
                            SpecialInstructions = this.SpecialInstructions
                        });

                    return PrescriptionID > 0;

                case enMode.Update:

                    return PrescriptionData.UpdatePrescription(
                        new UpdatePrescriptionRequest
                        {
                            PrescriptionID = this.PrescriptionID,
                            MedicationName = this.MedicationName,
                            Dosage = this.Dosage,
                            Frequency = this.Frequency,
                            StartDate = this.StartDate,
                            EndDate = this.EndDate,
                            SpecialInstructions = this.SpecialInstructions
                        });

                default:
                    return false;
            }
        }


        /* ================= STATIC ================= */
        public static Prescription Find(int id)
        {
            var dto = PrescriptionData.GetPrescriptionByID(id);
            return dto == null ? null : new Prescription(dto);
        }

        public static List<PrescriptionDTO> GetAll()
        {
            return PrescriptionData.GetAll();
        }
    }
}
