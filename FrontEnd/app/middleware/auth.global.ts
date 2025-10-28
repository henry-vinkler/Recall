export default defineNuxtRouteMiddleware(async (to) => {
  const userStore = useUserStore()

  // Skip auth check for login and register pages
  if (to.path === '/login' || to.path === '/register') {
    // If already logged in, redirect to home
    if (userStore.isLoggedIn) {
      return navigateTo('/')
    }
    return
  }

  // Try to restore user session if token exists
  if (!userStore.isLoggedIn && tokenManager.getToken()) {
    try {
      await userStore.fetchCurrentUser()
    } catch {
      // Failed to restore session, will redirect to login below
    }
  }

  // Redirect to login if not authenticated
  if (!userStore.isLoggedIn) {
    return navigateTo('/login')
  }
})
