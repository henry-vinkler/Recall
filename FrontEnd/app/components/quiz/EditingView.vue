<script setup lang="ts">
import { useQuizStore } from '~/stores/quizStore'

const quizStore = useQuizStore()
const { isGenerating, isSaving, isSaved } = storeToRefs(quizStore)

interface Props {
  quiz: Quiz
}

const props = defineProps<Props>()
const { quiz } = props

const emitQuizUpdate = defineEmits<{
  saveQuiz: []
  generateQuiz: []
}>()

const handleSaveQuiz = () => emitQuizUpdate('saveQuiz')
const handleGenerateQuiz = () => emitQuizUpdate('generateQuiz')
</script>

<template>
  <h2 class="px-4 mb-2 text-xl font-semibold">
    <UTextarea
      :model-value="quiz.title"
      autoresize
      :rows="1"
      variant="ghost"
      :ui="{ base: 'text-xl font-semibold' }"
      class="w-full"
      placeholder="Sisesta pealkiri..."
      @update:model-value="
        newTitle => {
          quiz.title = newTitle
          quizStore.isSaved = false
        }
      "
    />
  </h2>

  <div class="flex items-center px-4 gap-6 pb-2">
    <span class="text-sm text-gray-600 dark:text-gray-400">
      {{ quiz.questions.length }} küsimust
    </span>
    <span class="flex gap-3">
      <UButton
        :label="isSaved ? 'Salvestatud' : 'Salvesta'"
        :icon="isSaved ? 'i-lucide-check' : 'i-lucide-save'"
        size="sm"
        :variant="isSaved ? 'outline' : 'solid'"
        :color="isSaved ? 'success' : 'warning'"
        :loading="isSaving"
        :disabled="isSaved"
        class="rounded-full"
        @click="handleSaveQuiz"
      />
      <UButton
        label="Genereeri"
        icon="i-lucide-refresh-cw"
        size="sm"
        color="neutral"
        variant="ghost"
        :loading="isGenerating"
        class="rounded-full"
        @click="handleGenerateQuiz"
      />
    </span>
  </div>

  <div class="h-full min-h-0 flex flex-col">
    <div class="flex-1 min-h-0 h-full overflow-y-auto px-4 p-2">
      <QuizQuestionCard
        v-for="(question, index) in quiz.questions"
        :key="question.id"
        :question="question"
        :question-number="index + 1"
        @update:question="
          updated => {
            quiz.questions.splice(index, 1, updated!)
            quizStore.isSaved = false
          }
        "
      />
    </div>
  </div>
</template>
