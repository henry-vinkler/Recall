export enum UserRole {
  Admin = 0,
  Basic = 1
}

export interface User {
  id: string
  email: string
  username: string
  firstName: string
  lastName: string
  role: UserRole
  createdAt: Date
}
