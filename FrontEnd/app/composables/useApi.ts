import type { NitroFetchOptions, NitroFetchRequest } from 'nitropack'
import { tokenManager } from '~/utils/tokenManager'

export const useApi = () => {
  const runtimeConfig = useRuntimeConfig()

  const customFetch = async <T>(
    url: string,
    options?: NitroFetchOptions<NitroFetchRequest>
  ) => {
    const token = tokenManager.getToken()

    const headers: Record<string, string> = {
      ...((options?.headers as Record<string, string>) || {})
    }

    if (token && !tokenManager.isTokenExpired(token)) {
      headers.Authorization = `Bearer ${token}`
    }

    try {
      return await $fetch<T>(url, {
        baseURL: runtimeConfig.public.backendApiUrl as string,
        ...options,
        headers
      })
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      // Handle 401 Unauthorized
      if (error?.response?.status === 401) {
        tokenManager.removeToken()
        if (
          typeof window !== 'undefined' &&
          !window.location.pathname.includes('/login')
        ) {
          navigateTo('/login')
        }
      }

      // Re-throw error for component handling
      throw error
    }
  }

  return { customFetch }
}
