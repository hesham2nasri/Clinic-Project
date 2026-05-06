export type MedicalRecord = {
  medicalRecordID: number
  appointmentID: number
  visitDescription: string
  diagnosis: string
  additionalNotes: string
}

export type CreateMedicalRecordRequest = {
  appointmentID: number
  visitDescription: string
  diagnosis: string
  additionalNotes: string
}

export type UpdateMedicalRecordRequest = {
  medicalRecordID?: number
  visitDescription: string
  diagnosis: string
  additionalNotes: string
}
