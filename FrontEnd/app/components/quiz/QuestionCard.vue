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
  <UCard 
  class="outline-none mb-4"
  variant="soft"
  >
    <template #header>
      <h3 class="text-lg font-medium flex items-center gap-1">
        {{ questionNumber }}. 
          <UTextarea
          :model-value="question.text"
          @update:model-value="setQuestionText($event)"
          autoresize
          :rows="1"
          variant="none"
          :ui="{ base: 'text-lg font-medium p-0' }"
          class="flex-1 p-0 resize-none outline-none"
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
        :ui="{ body: 'py-3 sm:py-3' }"
      >
        <div class="flex items-center justify-between gap-2">
          <UTextarea
            :model-value="answer.text"
            @update:model-value="setAnswerText(answer.id, $event)"
            autoresize
            :rows="1"
            variant="none"
            :ui="{ base: 'text-m p-1' }"
            class="flex-1 p-0 resize-none outline-none"
          />
          <UButton
            class="group rounded-full p-0"
            variant="link"
            :color="answer.isCorrect ? 'success' : 'neutral'"
            :aria-pressed="answer.isCorrect"
            @click="toggleAnswerCorrect(answer.id)"
          >
            <UIcon
              :name="answer.isCorrect ? 'i-lucide-check-circle-2' : 'i-lucide-circle'"
              class="size-6 transition-transform group-hover:scale-110"
            />
          </UButton>
        </div>
      </UCard>
    </div>
  </UCard>
</template>