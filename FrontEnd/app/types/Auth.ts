import type { User, UserRole } from './User'

export interface RegisterRequest {
  email: string
  username: string
  password: string
  confirmPassword: string
  firstName: string
  lastName: string
  role: UserRole
}

export interface LoginRequest {
  emailOrUsername: string
  password: string
}

export interface AuthResponse {
  token: string
  user: User
  expiresAt: string
}

export interface AuthError {
  message: string
  code?: string
}

export interface RateLimitError extends AuthError {
  retryAfter?: number
}
