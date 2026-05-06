import { api } from '../../api/axios'
import type { ChangePasswordRequest, CreateUserRequest, UpdateUserRequest, User } from '../../types/user'

export const getUsers = async () => {
  const response = await api.get<User[]>('/User/All')
  return response.data
}

export const getUserById = async (id: number) => {
  const response = await api.get<User>(`/User/${id}`)
  return response.data
}

export const createUser = async (data: CreateUserRequest) => {
  const response = await api.post<{ userId: number }>('/User', data)
  return response.data
}

export const updateUser = async (id: number, data: UpdateUserRequest) => {
  await api.put(`/User/${id}`, data)
}

export const deleteUser = async (id: number) => {
  await api.delete(`/User/${id}`)
}

export const changeUserPassword = async (id: number, data: ChangePasswordRequest) => {
  await api.put(`/User/${id}/ChangePassword`, data)
}
