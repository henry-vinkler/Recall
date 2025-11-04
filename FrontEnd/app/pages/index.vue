<script setup lang="ts">
const sourceStore = useQuizSourceStore()
const { categories } = storeToRefs(sourceStore)
const filter = ref('')
const selectedCategories = ref('')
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
          <QuizSourceAddModal />
          <!-- <DashboardHeaderButtonGroup /> -->
        </template>
      </UDashboardNavbar>

      <UDashboardToolbar class="py-4">
        <template #left>
          <UInput
            v-model="filter"
            icon="i-lucide-filter"
            size="md"
            variant="outline"
            placeholder="Filter..."
          />
          <!-- NOTE: The `-ms-1` class is used to align with the `DashboardSidebarCollapse` button here. -->
        </template>
        <template #right>
          <USelect
            v-model="selectedCategories"
            placeholder="Kategooria"
            :items="['Kõik', ...categories]"
            class="w-48"
          />
        </template>
      </UDashboardToolbar>
    </template>

    <template #body>
      <QuizSourceTable :filter-props="{ filter, categories: selectedCategories }" />
    </template>
  </UDashboardPanel>
</template>
