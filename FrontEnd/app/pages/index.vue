<script setup lang="ts">
import type { DropdownMenuItem } from '@nuxt/ui'

const isSourceModalOpen = ref(false)
const isGroupModalOpen = ref(false)

const dropdownItems = [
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
] satisfies DropdownMenuItem[][]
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
          <UDropdownMenu
            :items="dropdownItems"
            :ui="{
              item: 'text-xl sm:text-sm',
              label: 'text-lg sm:text-sm text-muted',
              itemLeadingIcon: 'mr-2 size-6 sm:size-5'
            }"
          >
            <UButton
              icon="i-lucide-plus"
              size="lg"
              class="rounded-full"
            />
          </UDropdownMenu>

          <QuizSourceAddModal v-model:open="isSourceModalOpen" />
          <GroupAddModal v-model:open="isGroupModalOpen" />
          <!-- <DashboardHeaderButtonGroup /> -->
        </template>
      </UDashboardNavbar>

      <!-- <UDashboardToolbar> </UDashboardToolbar> -->
    </template>

    <template #body>
      <QuizSourceTable />
    </template>
  </UDashboardPanel>
</template>
