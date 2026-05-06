import { api } from '../../api/axios'
import type { AddUserRoleRequest, UserRole } from '../../types/userRole'

export const getUserRoles = async () => {
  const response = await api.get<UserRole[]>('/UserRoles/All')
  return response.data
}

export const getRolesByUser = async (userId: number) => {
  const response = await api.get<UserRole[]>(`/UserRoles/User/${userId}`)
  return response.data
}

export const addRoleToUser = async (data: AddUserRoleRequest) => {
  await api.post('/UserRoles/Add%20Role%20To%20User', {
    userID: data.userID,
    roleID: data.roleID,
  })
}

export const deleteUserRole = async (userId: number, roleId: number) => {
  await api.delete('/UserRoles/Delete', {
    params: { userId, roleId },
  })
}
