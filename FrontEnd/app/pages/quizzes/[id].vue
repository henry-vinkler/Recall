<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'
import { useQuizSessionsStore } from '~/stores/quizSessionsStore'
import { useApi } from '~/composables/useApi'

const store = useQuizStore()
const { getQuizById } = store
const { currentQuiz, isLoading } = storeToRefs(store)
const route = useRoute()

const sessions = useQuizSessionsStore()
const { customFetch } = useApi()

const DEMO_USER_ID = 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'

onMounted(async () => {
  await getQuizById(route.params.id as string)
})

async function startQuizAttempt() {
  const quizId = currentQuiz.value?.id
  if (!quizId) return

  const res = await customFetch<{ sessionId: string; createdAt: string }>(
    'quiz-sessions/start',
    {
      method: 'POST',
      body: {
        quizId,
        userId: DEMO_USER_ID
      }
    }
  )

  sessions.setSession(res.sessionId, res.createdAt)
  navigateTo(`/quiz-attempt/${quizId}`)
}
</script>

<template>
  <UDashboardPanel>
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
        class="p-2"
      >
        <QuizDetailCard
          :quiz="currentQuiz"
          @start-quiz-attempt="startQuizAttempt"
        />
      </div>

      <div
        v-else-if="isLoading"
        class="flex items-center justify-center py-16"
      >
        <UIcon
          name="i-lucide-loader-2"
          class="text-4xl text-primary animate-spin"
        />
      </div>

      <div
        v-else
        class="p-2"
      >
        <UAlert
          color="warning"
          title="Ei leitud"
          description="Küsimustikku ei õnnestunud leida."
        />
      </div>
    </template>
  </UDashboardPanel>
</template>
