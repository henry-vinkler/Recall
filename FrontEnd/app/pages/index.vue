<script setup lang="ts">
import type { DropdownMenuItem } from '@nuxt/ui'

const isSourceModalOpen = ref(false)
const isGroupModalOpen = ref(false)

const dropdownItems: DropdownMenuItem[][] = [
  [
    {
      label: 'Allikas',
      icon: 'i-lucide-book-open',
      onSelect: () => (isSourceModalOpen.value = true)
    },
    {
      label: 'Grupp',
      icon: 'i-lucide-users',
      onSelect: () => (isGroupModalOpen.value = true)
    }
  ]
]
</script>

<template>
  <UDashboardPanel id="home">
    <template #header>
      <UDashboardNavbar
        title="Home"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <DashboardHeaderButtonGroup :items="dropdownItems" />

          <QuizSourceAddModal v-model:open="isSourceModalOpen" />
          <GroupAddModal v-model:open="isGroupModalOpen" />
        </template>
      </UDashboardNavbar>

      <!-- <UDashboardToolbar> </UDashboardToolbar> -->
    </template>

    <template #body>
      <QuizSourceTable />
    </template>
  </UDashboardPanel>
</template>
