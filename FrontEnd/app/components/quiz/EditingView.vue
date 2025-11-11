<script setup lang="ts">
import { useQuizStore } from '~/stores/quizStore'

const quizStore = useQuizStore()
const { currentQuiz } = storeToRefs(quizStore)

const emit = defineEmits<{
  'quiz-modified': []
}>()

const handleUpdateQuizTitle = (newTitle: string) => {
  if (currentQuiz.value) {
    currentQuiz.value.title = newTitle
    emit('quiz-modified')
  }
}

const handleUpdateQuestion = (updatedQuestion: Question | undefined, index: number) => {
  if (currentQuiz.value && updatedQuestion) {
    currentQuiz.value.questions.splice(index, 1, updatedQuestion)
    emit('quiz-modified')
  }
}
</script>

<template>
  <div class="mt-2.5 mb-0.5 text-sm text-muted">Küsimustik</div>
  <h2 class="text-xl font-semibold">
    <UTextarea
      :model-value="currentQuiz?.title"
      autoresize
      :rows="1"
      variant="ghost"
      :ui="{ base: 'text-xl font-semibold' }"
      class="w-full"
      placeholder="Sisesta pealkiri..."
      @update:model-value="handleUpdateQuizTitle($event)"
    />
  </h2>

  <div class="mt-5 mb-2 text-sm text-muted">Küsimused</div>
  <div class="flex-1 min-h-0 h-full overflow-y-auto">
    <QuizQuestionCard
      v-for="(question, index) in currentQuiz?.questions"
      :key="question.id"
      :question="question"
      :question-number="index + 1"
      @update:question="handleUpdateQuestion($event, index)"
    />
  </div>
</template>
