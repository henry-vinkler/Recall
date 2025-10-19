<script setup lang="ts">
import type { Question } from '~/types/Question'

interface Props {
  question: Question
  questionNumber: number
  showCorrectAnswer?: boolean
}

const props = withDefaults(defineProps<Props>(), {})

const questionModel = defineModel<Question>('question')

function setQuestionText(newText: string) {
  if (!questionModel.value) return
  questionModel.value = { ...questionModel.value, text: newText }
}

function setAnswerText(answerId: string, newText: string) {
  if (!questionModel.value) return
  const updatedAnswers = questionModel.value.answers.map(answer =>
    answer.id === answerId ? { ...answer, text: newText } : answer
  )
  questionModel.value = { ...questionModel.value, answers: updatedAnswers }
}

function toggleAnswerCorrect(answerId: string) {
  if (!questionModel.value) return
  const updatedAnswers = questionModel.value.answers.map(answer =>
    answer.id === answerId ? { ...answer, isCorrect: !answer.isCorrect } : answer
  )
  questionModel.value = { ...questionModel.value, answers: updatedAnswers }
}

</script>

<template>
  <UCard class="mb-4">
    <template #header>
      <h3 class="text-lg font-medium flex items-center gap-1">
        {{ questionNumber }}. 
          <input 
          type="text" 
          :value="question.text"
          class ="flex-1 outline-none"
          @input = "setQuestionText(($event.target as HTMLInputElement).value)"
        />
      </h3>
    </template>

    <div class="space-y-2">
      <UCard
        v-for="answer in question.answers"
        :key="answer.id"
        :class="{
          'bg-green-50 dark:bg-green-900/30 ring-1 ring-green-400': answer.isCorrect,
        }"
      >
        <div class="flex items-center justify-between gap-2">
          <input 
            type="text" 
            :value="answer.text"
            class ="border-none flex-1 outline-none"
            @input="setAnswerText(answer.id, ($event.target as HTMLInputElement).value)"
          />
          <button
            type="button"
            class=""
            :aria-pressed="answer.isCorrect"
            @click="toggleAnswerCorrect(answer.id)"
          >
            <UIcon
              v-if=" answer.isCorrect"
              name="i-lucide-check-circle-2"
              class="text-green-500"
            />
            <UIcon
              v-else
              name="i-lucide-circle"
              class="text-gray-400"
            />
          </button>
        </div>
      </UCard>
    </div>
  </UCard>
</template>