<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'

const store = useQuizStore()
const { items, isLoaded } = storeToRefs(store)
const route = useRoute()
const id = computed(() => String(route.params.id))

onMounted(async () => {
  if (!isLoaded.value) await store.getAll()
})

const quiz = computed(() => items.value.find(q => String(q.id) === id.value))

function start() {
  navigateTo(`/quiz-attempt/${id.value}`)
}
</script>

<template>
  <UDashboardPanel :ui="{ body: 'sm:pt-0' }">
    <template #header>
      <UDashboardNavbar :title="quiz?.title || 'Küsimustikud'">
        <template #leading><UDashboardSidebarCollapse /></template>
        <template #right>
          <UButton
            to="/quizzes"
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
      <div v-if="quiz" class="space-y-4">
        <UCard variant="subtle">
          <template #header>
            <h3 class="font-medium">{{ quiz.title }}</h3>
            <div class="text-sm text-muted">{{ quiz.createdAt }}</div>
          </template>

          <div class="text-sm text-muted">
            {{ quiz.description || 'Kirjeldus puudub' }}
          </div>

          <div class="flex justify-end mt-4">
            <UButton color="primary" icon="i-lucide-play" @click="start">
              Start
            </UButton>
          </div>
        </UCard>
      </div>

      <UAlert v-else color="warning" title="Ei leitud" description="Sellist küsimustikku ei ole olemas." />
    </template>
  </UDashboardPanel>
</template>
