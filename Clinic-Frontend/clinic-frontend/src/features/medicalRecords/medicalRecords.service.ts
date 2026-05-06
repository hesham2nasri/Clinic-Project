import { api } from '../../api/axios'
import type { CreateMedicalRecordRequest, MedicalRecord, UpdateMedicalRecordRequest } from '../../types/medicalRecord'

export const getMedicalRecords = async () => {
  const response = await api.get<MedicalRecord[]>('/MedicalRecords/AllMedicalRecord')
  return response.data
}

export const getMedicalRecordById = async (id: number) => {
  const response = await api.get<MedicalRecord>(`/MedicalRecords/MedicalRecordById/${id}`)
  return response.data
}

export const getMedicalRecordByAppointmentId = async (appointmentId: number) => {
  const response = await api.get<MedicalRecord>(`/MedicalRecords/MedicalRecordByAppointmentId/${appointmentId}`)
  return response.data
}

export const createMedicalRecord = async (data: CreateMedicalRecordRequest) => {
  const response = await api.post<MedicalRecord>('/MedicalRecords/Create', data)
  return response.data
}

export const updateMedicalRecord = async (id: number, data: UpdateMedicalRecordRequest) => {
  const response = await api.put<MedicalRecord>(`/MedicalRecords/UpdateMedicalRecord/${id}`, data)
  return response.data
}
