<script setup lang="ts">
const store = useQuizSourceStore()
onMounted(() => {
  store.loadQuizSources()
})
</script>

<template>
  <UDashboardPanel id="Õppematerjalid">
    <template #header>
      <UDashboardNavbar
        title="Õppematerjalid"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <!-- <DashboardHeaderButtonGroup /> -->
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
      <div class="grid grid-cols-2 gap-4 h-full">
        <div class="p-2 rounded flex flex-col h-full">
          <QuizSourceCardList title="Kaardid" />
        </div>
        <div class="p-2 rounded">Right column content</div>
      </div>
    </template>
  </UDashboardPanel>
</template>
