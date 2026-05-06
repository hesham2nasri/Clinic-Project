export type Role = 'Admin' | 'Doctor' | 'Patient'

export type LoginRequest = {
  usernameOrEmail: string
  password: string
}

export type AuthUser = {
  userId: number
  username: string
  email: string
  isActive: boolean
  roles: Role[]
}

export type AuthResponse = {
  accessToken: string
  accessTokenExpiresAt: string
  refreshToken: string
  refreshTokenExpiresAt: string
  user: AuthUser

  token: string
  expiresAt: string
}
