import { api } from '../../api/axios'
import type { CreateDoctorRequest, Doctor, UpdateDoctorRequest } from '../../types/doctor'

export const getDoctors = async () => {
  const response = await api.get<Doctor[]>('/Doctors/All')
  return response.data
}

export const getDoctorById = async (id: number) => {
  const response = await api.get<Doctor>(`/Doctors/${id}`)
  return response.data
}

export const createDoctor = async (data: CreateDoctorRequest) => {
  const response = await api.post<Doctor>('/Doctors', data)
  return response.data
}

export const updateDoctor = async (id: number, data: UpdateDoctorRequest) => {
  const response = await api.put<Doctor>(`/Doctors/${id}`, data)
  return response.data
}

export const deleteDoctor = async (id: number) => {
  await api.delete(`/Doctors/${id}`)
}
