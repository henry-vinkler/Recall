<script setup lang="ts">
const store = useQuestionnaireStore()
onMounted(() => { store.load() }) 
const items = computed(() => store.items)
</script>

<template>
  <UDashboardPanel :ui="{ body: 'sm:pt-0' }">
    <template #header>
      <UDashboardNavbar title="Küsimustikud">
        <template #leading><UDashboardSidebarCollapse /></template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div class="space-y-3">
        <UCard
          v-for="q in items"
          :key="q.id"
          variant="soft"
          class="w-full"
          :ui="{ header: 'flex flex-col gap-1' }"
        >
          <template #header>
            <div class="flex items-center justify-between">
              <h3 class="font-medium text-highlighted">{{ q.title }}</h3>
              <ULink :to="`/questionnaires/${q.id}`" class="no-underline">
                <UButton size="sm" variant="ghost" icon="i-lucide-eye" label="Vaata" />
              </ULink>
            </div>
            <div class="text-sm text-muted">{{ q.description }}</div>
          </template>
        </UCard>

        <div v-if="!items.length" class="py-12 text-center text-muted">
          Midagi ei ole veel siin.
        </div>
      </div>
    </template>
  </UDashboardPanel>
</template>
