import { api } from '../../api/axios'
import type { CreateRoleRequest, Role } from '../../types/role'

export const getRoles = async () => {
  const response = await api.get<Role[]>('/Roles/All')
  return response.data
}

export const getRoleById = async (id: number) => {
  const response = await api.get<Role>(`/Roles/${id}`)
  return response.data
}

export const createRole = async (data: CreateRoleRequest) => {
  const response = await api.post<Role>('/Roles', data)
  return response.data
}

export const deleteRole = async (id: number) => {
  await api.delete(`/Roles/${id}`)
}
