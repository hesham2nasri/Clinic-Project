import { api } from '../../api/axios'
import type { CreatePatientRequest, Patient, UpdatePatientRequest } from '../../types/patient'

export const getPatients = async () => {
  const response = await api.get<Patient[]>('/Patients/All')
  return response.data
}

export const getPatientById = async (id: number) => {
  const response = await api.get<Patient>(`/Patients/${id}`)
  return response.data
}

export const createPatient = async (data: CreatePatientRequest) => {
  const response = await api.post<Patient>('/Patients', data)
  return response.data
}

export const updatePatient = async (id: number, data: UpdatePatientRequest) => {
  const response = await api.put<Patient>(`/Patients/${id}`, data)
  return response.data
}

export const deletePatient = async (id: number) => {
  await api.delete(`/Patients/${id}`)
}
