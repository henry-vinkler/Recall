<script setup lang="ts">
import { useQuizSessionsStore } from '~/stores/quizSessionsStore'

const quiz = useQuizSessionsStore()
const route = useRoute()

onMounted(() => {
  const id = String(route.params.id ?? route.query.quizId ?? '')
  if (id) {
    quiz.loadByQuizId(id)
  }
})

function handlePrimaryAction() {
  if (!quiz.isSubmitted) {
    quiz.submitAnswer()
  } else {
    quiz.goToNextQuestion()
  }
}
</script>

<template>
  <UDashboardPanel
    id="Küsimustik"
    :ui="{ body: 'py-0' }"
  >
    <template #header>
      <UDashboardNavbar
        :title="quiz.quiz?.title ?? 'Küsimustik'"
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
            :model-value="quiz.currentQuestionIndex"
            :max="quiz.questions.length || 1"
            size="sm"
          />
          <div class="absolute top-17 right-8 text-xs md:text-sm">
            {{ quiz.progressLabel }}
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
          v-if="quiz.currentQuestion"
          #left
        >
          <!-- Question card -->
          <UCard
            variant="outline"
            :ui="{
              root: 'md:max-w-2xl md:min-w-lg',
              header: 'flex items-baseline gap-4',
              body: 'py-6 md:py-8'
            }"
          >
            <template #header>
              <UAvatar
                :text="String(quiz.currentQuestionIndex + 1)"
                size="lg"
              />
              <p class="text-lg font-medium">
                {{ quiz.currentQuestion.text }}
              </p>
            </template>

            <!-- Answers -->
            <UPageList class="gap-3">
              <UPageCard
                v-for="(opt, i) in quiz.currentQuestion.answers"
                :key="opt.id"
                variant="soft"
                :ui="{ body: 'flex items-center gap-4' }"
                class="cursor-pointer"
                :highlight="quiz.selectedAnswerId === opt.id"
                :highlight-color="quiz.getHighlightColor(opt.id!)"
                @click="quiz.selectAnswer(opt.id!)"
              >
                <template #body>
                  <UAvatar :text="quiz.getLabelForIndex(i)" />
                  <span>
                    {{ opt.text }}
                  </span>
                </template>
              </UPageCard>
            </UPageList>

            <!-- Submit / Next -->
            <template #footer>
              <UButton
                size="xl"
                block
                :color="quiz.isSubmitted ? 'success' : 'primary'"
                :disabled="
                  (!quiz.isSubmitted && !quiz.canSubmitAnswer)
                    || (quiz.isSubmitted && !quiz.canGoToNext)
                "
                @click="handlePrimaryAction"
              >
                {{ quiz.primaryActionLabel }}
              </UButton>
            </template>
          </UCard>
        </template>

        <!-- Answer explanation area -->
        <!-- <template #right></template> -->
      </TwoColumns>
    </template>
  </UDashboardPanel>
</template>
