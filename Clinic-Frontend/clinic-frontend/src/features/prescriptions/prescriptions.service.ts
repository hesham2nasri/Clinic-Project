import { api } from '../../api/axios'
import type { CreatePrescriptionRequest, Prescription, UpdatePrescriptionRequest } from '../../types/prescription'

export const getPrescriptions = async () => {
  const response = await api.get<Prescription[]>('/Prescriptions/All')
  return response.data
}

export const getPrescriptionById = async (id: number) => {
  const response = await api.get<Prescription>(`/Prescriptions/${id}`)
  return response.data
}

export const createPrescription = async (data: CreatePrescriptionRequest) => {
  const response = await api.post<Prescription>('/Prescriptions/Create', data)
  return response.data
}

export const updatePrescription = async (id: number, data: UpdatePrescriptionRequest) => {
  const response = await api.put<Prescription>(`/Prescriptions/Update/${id}`, data)
  return response.data
}
