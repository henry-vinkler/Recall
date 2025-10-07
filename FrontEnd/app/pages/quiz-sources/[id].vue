<script setup lang="ts">
const { getQuizSourceBySlug } = useQuizSourceStore()
const route = useRoute()

const quizSource = computed(() => getQuizSourceBySlug(route.params.id))
</script>

<template>
  <UDashboardPanel id="Õppematerjalid">
    <template #header>
      <UDashboardNavbar title="Õppematerjalid" :ui="{ right: 'gap-3' }">
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <QuizSourceAddModal />
          <DashboardHeaderButtonGroup />
        </template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div class="grid grid-cols-2 gap-4 h-full">
        <div class="p-2 rounded flex flex-col h-full">
          {{ $route.params.id }}
          <h1>{{ quizSource?.title }}</h1>
          <p>{{ quizSource?.category }}</p>
          <p>{{ quizSource?.description }}</p>
          <p>{{ quizSource?.content }}</p>
          <p>{{ quizSource?.createdAt }}</p>
        </div>
        <div class="p-2 rounded">Right column content</div>
      </div>
    </template>
  </UDashboardPanel>
</template>
