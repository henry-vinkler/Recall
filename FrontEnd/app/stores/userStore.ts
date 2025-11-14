import { defineStore } from 'pinia'
import type { User } from '~/types/User'
import type { RegisterRequest, LoginRequest, AuthResponse } from '~/types/Auth'
import { tokenManager } from '~/utils/tokenManager'

export const useUserStore = defineStore('user', () => {
  const api = useApi()

  const currentUser = ref<User | null>(null)
  const token = ref<string | null>(null)
  const isLoading = ref(false)

  const isLoggedIn = computed(() => !!currentUser.value && !!token.value)
  const userRole = computed(() => (currentUser.value?.role === 0 ? 'Admin' : 'Basic'))
  const username = computed(() => currentUser.value?.username)
  const userFullname = computed(() => {
    if (currentUser.value?.firstName && currentUser.value?.lastName) {
      return currentUser.value?.firstName + ' ' + currentUser.value?.lastName
    } else return undefined
  })

  async function register(request: RegisterRequest): Promise<void> {
    isLoading.value = true
    try {
      const response = await api.customFetch<AuthResponse>('/auth/register', {
        method: 'POST',
        body: request
      })

      token.value = response.token
      currentUser.value = response.user
      tokenManager.setToken(response.token)
    } catch (error) {
      console.error('Registration error:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  async function login(request: LoginRequest): Promise<void> {
    isLoading.value = true
    try {
      const response = await api.customFetch<AuthResponse>('/auth/login', {
        method: 'POST',
        body: request
      })

      token.value = response.token
      currentUser.value = response.user
      tokenManager.setToken(response.token)
    } catch (error) {
      console.error('Login error:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  async function fetchCurrentUser(): Promise<void> {
    const storedToken = tokenManager.getToken()
    if (!storedToken || tokenManager.isTokenExpired(storedToken)) {
      logout()
      return
    }

    isLoading.value = true
    try {
      const user = await api.customFetch<User>('/auth/me')
      currentUser.value = user
      token.value = storedToken
    } catch (error) {
      console.error('Failed to fetch current user:', error)
      logout()
    } finally {
      isLoading.value = false
    }
  }

  function logout(): void {
    currentUser.value = null
    token.value = null
    tokenManager.removeToken()

    if (typeof window !== 'undefined') {
      navigateTo('/login')
    }
  }

  return {
    currentUser,
    token,
    isLoading,
    isLoggedIn,
    userRole,
    username,
    userFullname,
    register,
    login,
    fetchCurrentUser,
    logout
  }
})
