<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'

const store = useQuizStore()
const { getQuizById } = store
const { currentQuiz, isLoading } = storeToRefs(store)
const route = useRoute()

onMounted(async () => {
  await getQuizById(route.params.id as string)
})

function startQuizAttempt() {
  navigateTo(`/quiz-attempt/${currentQuiz.value?.id}`)
}
</script>

<template>
  <UDashboardPanel :ui="{ body: '' }">
    <template #header>
      <UDashboardNavbar :title="currentQuiz?.title || 'Küsimustikud'">
        <template #leading><UDashboardSidebarCollapse /></template>
        <template #right />
      </UDashboardNavbar>

      <UDashboardToolbar>
        <template #left>
          <UButton
            label="Tagasi"
            variant="ghost"
            size="sm"
            to="/quizzes"
            color="neutral"
            icon="i-lucide-arrow-left"
            class="rounded-full"
          />
        </template>
      </UDashboardToolbar>
    </template>

    <template #body>
      <div
        v-if="currentQuiz"
        class="space-y-4"
      >
        <UCard variant="subtle">
          <template #header>
            <h3 class="font-medium">{{ currentQuiz.title }}</h3>
            <div class="text-sm text-muted">{{ currentQuiz.createdAt }}</div>
          </template>

          <div class="text-sm text-muted">Kirjeldus puudub</div>

          <div class="flex justify-end mt-4">
            <UButton
              color="primary"
              icon="i-lucide-play"
              @click="startQuizAttempt"
            >
              Start
            </UButton>
          </div>
        </UCard>
      </div>

      <UIcon
        v-else-if="isLoading"
        name="i-lucide-loader-2"
        class="my-16 text-4xl text-primary animate-spin"
      />

      <UAlert
        v-else
        color="warning"
        title="Ei leitud"
        description="Küsimustikku ei õnnestunud leida."
      />
    </template>
  </UDashboardPanel>
</template>
