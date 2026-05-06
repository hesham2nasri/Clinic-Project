import { api } from '../../api/axios'
import type { CreatePaymentRequest, Payment, UpdatePaymentRequest } from '../../types/payment'

export const getPayments = async () => {
  const response = await api.get<Payment[]>('/Payments/All')
  return response.data
}

export const getPaymentById = async (id: number) => {
  const response = await api.get<Payment>(`/Payments/${id}`)
  return response.data
}

export const createPayment = async (data: CreatePaymentRequest) => {
  const response = await api.post<Payment>('/Payments/Create', data)
  return response.data
}

export const updatePayment = async (id: number, data: UpdatePaymentRequest) => {
  const response = await api.put<Payment>(`/Payments/Update/${id}`, data)
  return response.data
}

export const deletePayment = async (id: number) => {
  await api.delete(`/Payments/${id}`)
}
