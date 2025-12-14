export default defineNuxtRouteMiddleware(async to => {
  const userStore = useUserStore()

  if (to.path === '/login' || to.path === '/register' || to.path === '/pricing') {
    if (userStore.isLoggedIn) {
      return navigateTo('/')
    }
    return
  }

  if (!userStore.isLoggedIn && tokenManager.getToken()) {
    try {
      await userStore.fetchCurrentUser()
    } catch {
      return navigateTo('/login')
    }
  }

  if (!userStore.isLoggedIn) {
    return navigateTo('/login')
  }
})
