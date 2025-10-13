<script setup lang="ts">
import { useDateFormat } from '@vueuse/core'
import type { Questionnaire } from '~/types/Questionnaire'

const store = useQuestionnaireStore()
onMounted(() => { if (!store.items.length) store.load() })

const route = useRoute()
const id = computed(() => route.params.id)

const questionnaire = computed<Questionnaire | undefined>(
  () => store.getById(id.value as string)
)

const createdAt = computed(() => {
  const d = questionnaire.value?.createdAt
  return d ? useDateFormat(new Date(d), 'DD.MM.YYYY HH:mm').value : ''
})
</script>

<template>
  <UDashboardPanel :ui="{ body: 'sm:pt-0' }">
    <template #header>
      <UDashboardNavbar :title="questionnaire?.title || 'Küsimustikud'">
        <template #leading><UDashboardSidebarCollapse /></template>
        <template #right>
          <UButton
            to="/questionnaires"
            size="sm"
            variant="ghost"
            color="neutral"
            icon="i-lucide-arrow-left"
            label="Tagasi"
            class="rounded-full"
          />
        </template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div v-if="questionnaire" class="space-y-4">
        <UCard variant="subtle">
          <template #header>
            <h3 class="font-medium">{{ questionnaire.title }}</h3>
            <div class="text-sm text-muted">{{ createdAt }}</div>
          </template>

          <p class="text-default whitespace-pre-line">
            {{ questionnaire.description }}
          </p>
        </UCard>
      </div>

      <UAlert
        v-else
        color="warning"
        title="Ei leitud"
        description="Sellist küsimustikku ei ole olemas või see on eemaldatud."
        class="my-8"
      />
    </template>
  </UDashboardPanel>
</template>
