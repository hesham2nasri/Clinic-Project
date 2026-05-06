export type Doctor = {
  doctorId: number
  userId: number
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string | null
  specialization: string
}

export type CreateDoctorRequest = {
  userId: number
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string | null
  specialization: string
}

export type UpdateDoctorRequest = {
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string | null
  specialization: string
}
