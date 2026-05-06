import { api } from '../../api/axios'
import type { Appointment, CreateAppointmentRequest, UpdateAppointmentRequest } from '../../types/appointment'

export const getAppointments = async () => {
  const response = await api.get<Appointment[]>('/appointments/all')
  return response.data
}

export const getAppointmentById = async (id: number) => {
  const response = await api.get<Appointment>(`/appointments/${id}`)
  return response.data
}

export const createAppointment = async (data: CreateAppointmentRequest) => {
  const response = await api.post<Appointment>('/appointments/AddAppointment', data)
  return response.data
}

export const updateAppointment = async (id: number, data: UpdateAppointmentRequest) => {
  const response = await api.put<Appointment>(`/appointments/${id}`, data)
  return response.data
}

export const cancelAppointment = async (id: number) => {
  await api.patch(`/appointments/${id}/cancel`)
}

export const completeAppointment = async (id: number) => {
  await api.patch(`/appointments/${id}/complete`)
}
