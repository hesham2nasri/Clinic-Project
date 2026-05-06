import axios from 'axios'
import { getToken } from '../auth/token'

export const api = axios.create({
  baseURL: 'https://localhost:7175/api', // عدل حسب البورت تبعك
})

api.interceptors.request.use((config) => {
  const token = getToken()

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }

  return config
})
