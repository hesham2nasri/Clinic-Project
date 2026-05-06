export type Prescription = {
  prescriptionID: number
  medicalRecordID: number
  medicationName: string
  dosage: string
  frequency: string
  startDate: string | null
  endDate: string | null
  specialInstructions: string
}

export type CreatePrescriptionRequest = {
  medicalRecordID: number
  medicationName: string
  dosage: string
  frequency: string
  startDate: string | null
  endDate: string | null
  specialInstructions: string
}

export type UpdatePrescriptionRequest = {
  prescriptionID?: number
  medicationName: string
  dosage: string
  frequency: string
  startDate: string | null
  endDate: string | null
  specialInstructions: string
}
