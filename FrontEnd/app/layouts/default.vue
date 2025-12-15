<script setup lang="ts">
const toast = useToast()
const userStore = useUserStore()
const { loadQuizSources, loadCategories } = useQuizSourceStore()
const open = ref(false)

onMounted(async () => {
  if (userStore.isLoggedIn) {
    await loadQuizSources()
    await loadCategories()
  }

  const cookie = useCookie('cookie-consent')
  if (cookie.value === 'accepted') {
    return
  }

  toast.add({
    title: 'We use first-party cookies to enhance your experience on our website.',
    duration: 0,
    close: false,
    actions: [
      {
        label: 'Accept',
        color: 'neutral',
        variant: 'outline',
        onClick: () => {
          cookie.value = 'accepted'
        }
      },
      {
        label: 'Opt out',
        color: 'neutral',
        variant: 'ghost'
      }
    ]
  })
})
</script>

<template>
  <UDashboardGroup unit="rem">
    <UDashboardSidebar
      id="default"
      v-model:open="open"
      collapsible
      resizable
      class="bg-elevated/25"
      :ui="{ footer: '' }"
    >
      <template #header="{ collapsed }">
        <ULink
          to="/dashboard"
          class="no-underline text-default"
          :active="false"
        >
          <div class="flex mx-3 gap-3 m-auto items-center">
            <RecallLogo
              color="#00DC82"
              size="size-7"
            />
            <span
              v-if="!collapsed"
              class="font-bold text-lg mt-0.5"
            >Recall App</span>
          </div>
        </ULink>
      </template>

      <template #default>
        <DashboardNavigation />
      </template>

      <template #footer="{ collapsed }">
        <UserMenu :collapsed="collapsed" />
      </template>
    </UDashboardSidebar>

    <slot />
  </UDashboardGroup>
</template>
