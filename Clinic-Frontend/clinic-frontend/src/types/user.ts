export type User = {
  userId: number
  username: string
  email: string
  isActive: boolean
}

export type CreateUserRequest = {
  username: string
  email: string
  password: string
}

export type UpdateUserRequest = {
  userId?: number
  username: string
  email: string
  isActive: boolean
}

export type ChangePasswordRequest = {
  newPassword: string
}
