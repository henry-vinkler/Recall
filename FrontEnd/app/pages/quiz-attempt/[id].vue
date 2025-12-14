<script setup lang="ts">
import { useQuizSessionsStore } from '~/stores/quizSessionsStore'

const quizSession = useQuizSessionsStore()
const route = useRoute()
const router = useRouter()

onMounted(async () => {
  const id = String(route.params.id ?? route.query.quizId ?? '')
  if (!id) return
  await quizSession.initializeSession(id)
})

async function handlePrimaryAction() {
  if (!quizSession.isAnswerSubmitted) {
    await quizSession.submitAnswer()
    return
  }

  if (quizSession.isLastQuestion) {
    const sessionId = quizSession.quizSession?.id
    if (!sessionId) return
    await router.push(`/quiz-results/${sessionId}`)
  } else {
    quizSession.goToNextQuestion()
  }
}

const isDisabled = computed(
  () =>
    (!quizSession.isAnswerSubmitted && !quizSession.canSubmitAnswer) ||
    (quizSession.isAnswerSubmitted && !quizSession.canGoToNext)
)

const submitIcon = computed(() => {
  if (quizSession.isLastQuestion && quizSession.isAnswerSubmitted) return ''
  if (quizSession.isAnswerSubmitted) return 'lucide-arrow-right'
  return 'lucide-check'
})
</script>

<template>
  <UDashboardPanel
    id="Küsimustik"
    :ui="{ body: 'py-0' }"
  >
    <template #header>
      <UDashboardNavbar
        :title="quizSession.quiz?.title ?? 'Küsimustik'"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <!-- <DashboardHeaderButtonGroup /> -->
        </template>
      </UDashboardNavbar>

      <UDashboardToolbar :ui="{ root: 'border-none min-h-fit' }">
        <div class="w-full">
          <UProgress
            :model-value="quizSession.currentQuestionIndex"
            :max="quizSession.questions.length || 1"
            size="sm"
          />
          <div class="absolute top-17 right-8 text-xs md:text-sm">
            {{ quizSession.progressLabel }}
          </div>
        </div>
      </UDashboardToolbar>
    </template>

    <template #body>
      <TwoColumns
        :ui="{
          root: 'my-auto',
          right: 'hidden md:block h-full'
        }"
      >
        <template
          v-if="quizSession.currentQuestion"
          #left
        >
          <!-- Question card -->
          <UCard
            variant="outline"
            :ui="{
              root: 'md:max-w-xl md:min-w-lg',
              header: 'flex items-baseline gap-4',
              body: 'py-6 md:py-8'
            }"
          >
            <template #header>
              <UAvatar
                :text="String(quizSession.currentQuestionIndex + 1)"
                size="lg"
              />
              <p class="text-lg font-medium">
                {{ quizSession.currentQuestion.text }}
              </p>
            </template>

            <!-- Answers -->
            <UPageList class="gap-3">
              <UPageCard
                v-for="(opt, i) in quizSession.currentQuestion.answers"
                :key="opt.id"
                variant="soft"
                :ui="{
                  body: 'flex items-center gap-4',
                  footer: 'pt-2'
                }"
                :class="{
                  'opacity-40': quizSession.isAnswerMuted(opt.id!),
                  'pointer-events-none': quizSession.isAnswerSubmitted,
                  'cursor-pointer': !quizSession.isAnswerSubmitted,
                  'translate-all duration-250': true
                }"
                :highlight="quizSession.isAnswerHighlighted(opt.id!)"
                :highlight-color="quizSession.getHighlightColor(opt.id!)"
                @click="
                  !quizSession.isAnswerSubmitted && quizSession.selectAnswer(opt.id!)
                "
              >
                <template #body>
                  <UAvatar :text="quizSession.getLabelForIndex(i)" />
                  <span>
                    {{ opt.text }}
                  </span>
                </template>

                <template
                  v-if="
                    quizSession.isAnswerSubmitted
                      && opt.id === quizSession.correctAnswerId
                      && quizSession.explanation
                  "
                  #footer
                >
                  <div class="text-sm text-gray-600 dark:text-gray-400">
                    {{ quizSession.explanation }}
                  </div>
                </template>
              </UPageCard>
            </UPageList>

            <!-- Submit / Next -->
            <template #footer>
              <UButton
                size="xl"
                block
                :disabled="isDisabled"
                @click="handlePrimaryAction"
              >
                {{ quizSession.primaryActionLabel }}
                <UIcon
                  :name="submitIcon"
                  size="20"
                />
              </UButton>
            </template>
          </UCard>
        </template>
      </TwoColumns>
    </template>
  </UDashboardPanel>
</template>
