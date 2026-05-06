export type AppointmentStatus = 'Scheduled' | 'Cancelled' | 'Completed'

export type Appointment = {
  appointmentID: number
  patientID: number
  doctorID: number
  appointmentDate: string
  status: AppointmentStatus | string
}

export type CreateAppointmentRequest = {
  patientID: number
  doctorID: number
  appointmentDate: string
}

export type UpdateAppointmentRequest = {
  appointmentDate: string
  status: AppointmentStatus | string
}
