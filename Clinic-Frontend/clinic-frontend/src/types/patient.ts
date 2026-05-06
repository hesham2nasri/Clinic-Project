export type Patient = {
  patientId: number
  userId: number
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string | null
  phone: string
}

export type CreatePatientRequest = {
  userId: number
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string | null
  phone: string
}

export type UpdatePatientRequest = {
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string | null
  phone: string
}
