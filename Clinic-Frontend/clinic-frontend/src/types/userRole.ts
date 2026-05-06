export type UserRole = {
  userID: number
  roleID: number
  roleName: string
}

export type AddUserRoleRequest = {
  userID: number
  roleID: number
}
