<script setup lang="ts">
import DashboardHeaderButtonGroup from '../components/DashboardHeaderButtonGroup.vue'
</script>

<template>
  <UDashboardPanel id="Õppematerjalid">
    <template #header>
      <UDashboardNavbar title="Õppematerjalid" :ui="{ right: 'gap-3' }">
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <LearningMaterialsAddModal />
          <DashboardHeaderButtonGroup />
        </template>
      </UDashboardNavbar>

      <!-- <UDashboardToolbar>
        <template #left>
          UDashboardToolbar #left
        </template>
        <template #right>
          <LearningMaterialsAddModal />
        </template>
      </UDashboardToolbar> -->
    </template>

    <template #body>
      <div class="grid grid-cols-2 gap-4">
        <div class="p-4 rounded">
          <LearningMaterialsCardList title="Kaardid" />
        </div>
        <div class="p-4 rounded">
          Right column content
        </div>
      </div>
    </template>
  </UDashboardPanel>
</template>
