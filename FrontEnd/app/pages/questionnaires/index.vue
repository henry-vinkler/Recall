<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuestionnaireStore } from '~/stores/questionnaireStore'

const store = useQuestionnaireStore()
const { items, isLoaded } = storeToRefs(store)

onMounted(async () => {
  if (!isLoaded.value) await store.load()         // GET /questionnaires
})

function open(qId: number) {
  navigateTo(`/questionnaires/${qId}`)
}
</script>

<template>
  <UDashboardPanel id="questionnaires">
    <template #header>
      <UDashboardNavbar title="Küsimustikud" :ui="{ right: 'gap-3' }">
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>
        <template #right>
          <!-- при необходимости тут будут твои кнопки для опросников -->
          <!-- <UButton icon="i-lucide-plus" label="Lisa" /> -->
        </template>
      </UDashboardNavbar>

      <UDashboardToolbar>
        <template #left>
          <!-- сюда можно позже добавить поиск/фильтры по опросникам -->
        </template>
      </UDashboardToolbar>
    </template>

    <template #body>
      <div class="space-y-3">
        <UCard v-if="!items.length" variant="subtle">
          <p class="text-sm text-muted">Midagi ei ole veel siin.</p>
        </UCard>

        <UCard
          v-for="q in items"
          :key="q.id"
          variant="soft"
          class="w-full"
          :ui="{ header: 'flex items-center justify-between' }"
          @click="open(q.id)"
        >
          <template #header>
            <div>
              <h3 class="font-medium text-highlight">{{ q.title }}</h3>
              <div class="text-sm text-muted">{{ q.description }}</div>
            </div>

            <UButton
              size="sm"
              variant="ghost"
              icon="i-lucide-chevron-right"
              class="no-underline"
            >
              Vaata
            </UButton>
          </template>
        </UCard>
      </div>
    </template>
  </UDashboardPanel>
</template>
