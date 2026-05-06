import { api } from '../api/axios'
import type { AuthResponse, LoginRequest } from '../types/auth'

export const login = async (data: LoginRequest) => {
  const response = await api.post<AuthResponse>('/Auth/Login', data)
  return response.data
}
