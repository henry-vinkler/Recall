export enum UserRole {
  Admin = 0,
  Student = 1,
  Basic = 2,
  Premium = 3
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
