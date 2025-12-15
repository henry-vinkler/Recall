<script setup lang="ts">
import { useQuizSessionsStore } from '~/stores/quizSessionsStore'
import { useQuizStore } from '~/stores/quizStore'
import { useQuizSourceStore } from '~/stores/quizSourceStore'
import type { QuizSessionSummary } from '~/types/QuizSessionSummary'

const route = useRoute()
const router = useRouter()

const sessionId = computed(() => route.params.id as string)

const quizSessions = useQuizSessionsStore()
const quizStore = useQuizStore()
const quizSourceStore = useQuizSourceStore()
const { currentQuiz } = storeToRefs(quizStore)
const { quizSource } = storeToRefs(quizSourceStore)

const summary = computed<QuizSessionSummary | null>(() => quizSessions.summary)
const isLoading = ref(true)

onMounted(async () => {
  if (!sessionId.value) return

  try {
    await quizSessions.loadSummary(sessionId.value)
    if (summary.value) await quizStore.getQuizById(summary.value.quizId)
    if (currentQuiz.value)
      await quizSourceStore.getQuizSourceById(currentQuiz.value.quizSourceId)
  } finally {
    isLoading.value = false
  }
})

const formattedDuration = computed(() => {
  if (!summary.value) return ''
  const totalSeconds = Math.round(summary.value.durationSeconds)
  const minutes = Math.floor(totalSeconds / 60)
  const seconds = totalSeconds % 60
  if (minutes === 0) return `${seconds}s`
  return `${minutes}min ${seconds}s`
})

const formattedDate = computed(() => {
  if (!summary.value) return ''
  return new Date(summary.value.startedAt).toLocaleString('et-EE', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
})

const sourcesSummary = computed(
  () => quizSource?.value?.description || 'Küsimustiku allikas'
)
const sourcesDetails = computed(
  () => quizSource?.value?.content || 'Allika sisu ei ole saadaval.'
)

function retryQuiz() {
  if (!summary.value) return
  router.push(`/quiz-attempt/${summary.value.quizId}`)
}

function goToQuizzes() {
  router.push('/quizzes')
}
</script>

<template>
  <UDashboardPanel
    id="quiz-results"
    :ui="{ body: 'sm:py-4' }"
  >
    <template #header>
      <UDashboardNavbar
        :title="summary ? summary.quizTitle : 'Küsimustiku kokkuvõte'"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div
        v-if="isLoading"
        class="flex justify-center items-center py-10"
      >
        <UIcon
          name="i-heroicons-arrow-path-20-solid"
          class="w-6 h-6 animate-spin text-gray-400"
        />
      </div>

      <div
        v-else-if="summary"
        class="mx-auto w-full"
      >
        <TwoColumns
          :ui="{
            root: 'min-h-full',
            left: 'h-full overflow-y-auto',
            right: 'h-full overflow-y-auto'
          }"
        >
          <template #left>
            <UCard
              class="mb-4"
              variant="soft"
            >
              <div>
                <h2 class="text-base sm:text-lg font-semibold mb-2">
                  {{ summary.quizTitle }}
                </h2>

                <div class="grid grid-cols-2 text-sm">
                  <div class="text-muted leading-none">
                    <p>Kuupäev</p>
                    <p>Aeg kokku</p>
                    <p>Sooritusi</p>
                  </div>

                  <div class="text-right leading-none">
                    <p>{{ formattedDate }}</p>
                    <p>{{ formattedDuration }}</p>
                    <p>{{ summary.retryCount }}</p>
                  </div>
                </div>
              </div>
            </UCard>

            <UCard
              class="mb-4"
              variant="soft"
            >
              <div>
                <h2 class="text-base sm:text-lg font-semibold mb-2">Õiged vastused</h2>

                <UProgress
                  :model-value="summary.correctPercentage"
                  :max="100"
                  color="success"
                  size="sm"
                  :ui="{
                    base: 'relative overflow-hidden rounded-full bg-error'
                  }"
                />

                <div class="grid grid-cols-2 text-sm">
                  <div class="text-muted leading-7">
                    <div>Küsimusi</div>
                    <div>Õiged vastused</div>
                    <div>Eksimused</div>
                  </div>

                  <div class="text-right leading-7">
                    <div>{{ summary.totalQuestions }}</div>
                    <div>{{ summary.correctAnswers }}</div>
                    <div>{{ summary.incorrectAnswers }}</div>
                  </div>
                </div>
              </div>
            </UCard>

            <UCard
              class="mb-4"
              variant="soft"
            >
              <div>
                <h2 class="text-base sm:text-lg font-semibold mb-2">Proovi uuesti</h2>

                <div class="grid gap-4 sm:grid-cols-2 text-sm">
                  <div class="flex flex-col justify-between">
                    <p class="text-muted mb-2">Tee sama küsimustik uuesti</p>

                    <UButton
                      label="Proovi uuesti"
                      size="md"
                      icon="lucide-refresh-cw"
                      :ui="{ base: 'justify-center' }"
                      @click="retryQuiz"
                    />
                  </div>

                  <div class="flex flex-col justify-between">
                    <p class="text-muted mb-2">Loo kohandatud küsimused</p>

                    <UButton
                      label="Loo küsimustik"
                      color="neutral"
                      size="md"
                      variant="outline"
                      disabled
                      :ui="{ base: 'justify-center' }"
                      @click="goToQuizzes"
                    />
                  </div>
                </div>
              </div>
            </UCard>
          </template>

          <template #right>
            <UCard variant="soft">
              <div class="flex items-center justify-between mb-3">
                <h2 class="text-base sm:text-lg font-semibold">Küsimused</h2>

                <UModal
                  :title="quizSource?.title"
                  :ui="{ content: 'max-w-xl sm:max-w-2xl' }"
                >
                  <UButton
                    label="Vaata allikat"
                    variant="outline"
                    size="md"
                    leading-icon="i-heroicons-book-open"
                  />

                  <template #body>
                    <p class="text-sm text-muted">
                      {{ sourcesSummary }}
                    </p>
                    <p class="mt-2">
                      {{ sourcesDetails }}
                    </p>
                  </template>
                </UModal>
              </div>

              <ul class="space-y-4">
                <li
                  v-for="(question, i) in summary.questions"
                  :key="question.questionId"
                  class="flex items-start gap-2"
                >
                  <UIcon
                    :name="
                      question.isCorrect
                        ? 'i-heroicons-check-circle-20-solid'
                        : 'i-heroicons-x-circle-20-solid'
                    "
                    :class="question.isCorrect ? 'text-green-500' : 'text-red-500'"
                    class="mt-1 w-4 h-4 shrink-0"
                  />

                  <div class="space-y-1">
                    <div class="text-sm sm:text-base font-medium">
                      {{ i + 1 }}. {{ question.questionText }}
                    </div>

                    <div class="text-xs sm:text-sm text-muted">
                      Sinu vastus: {{ question.selectedAnswerText || '–' }}
                    </div>
                    <div
                      v-if="!question.isCorrect"
                      class="text-xs sm:text-sm"
                    >
                      Õige vastus: {{ question.correctAnswerText || '–' }}
                    </div>
                  </div>
                </li>
              </ul>
            </UCard>
          </template>
        </TwoColumns>
      </div>

      <div
        v-else
        class="py-10 text-center text-sm text-muted"
      >
        Küsimustiku kokkuvõtet ei leitud.
      </div>
    </template>
  </UDashboardPanel>
</template>
