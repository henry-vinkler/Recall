export function useResponsive() {
  const isMobile = ref(false)
  let resizeTimeout: ReturnType<typeof setTimeout>

  const checkMobile = () => {
    isMobile.value = window.innerWidth < 768
  }

  const handleResize = () => {
    clearTimeout(resizeTimeout)
    resizeTimeout = setTimeout(checkMobile, 200)
  }

  onMounted(() => {
    checkMobile()
    window.addEventListener('resize', handleResize)
  })

  onBeforeUnmount(() => {
    window.removeEventListener('resize', handleResize)
  })

  return {
    isMobile: readonly(isMobile)
  }
}
