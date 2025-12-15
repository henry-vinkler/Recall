export default defineNuxtRouteMiddleware(async to => {
  const userStore = useUserStore()

  // Public routes that don't require authentication
  const publicRoutes = ['/', '/login', '/register', '/pricing']

  if (publicRoutes.includes(to.path)) {
    // If user is logged in and tries to access auth pages, redirect to dashboard
    if (
      userStore.isLoggedIn &&
      (to.path === '/login' || to.path === '/register' || to.path === '/pricing')
    ) {
      return navigateTo('/dashboard')
    }
    return
  }

  // Try to fetch user if token exists but user not loaded
  if (!userStore.isLoggedIn && tokenManager.getToken()) {
    try {
      await userStore.fetchCurrentUser()
    } catch {
      return navigateTo('/login')
    }
  }

  // Redirect to login if not authenticated
  if (!userStore.isLoggedIn) {
    return navigateTo('/login')
  }
})
