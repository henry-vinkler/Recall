<script setup lang="ts">
import type { Question } from '~/types/Question'

interface Props {
  question: Question
  questionNumber: number
  showCorrectAnswer?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  showCorrectAnswer: true
})

</script>

<template>
  <UCard class="mb-4">
    <template #header>
      <h3 class="text-lg font-medium">
        {{ questionNumber }}. {{ question.text }}
      </h3>
    </template>

    <div class="space-y-2">
      <UCard
        v-for="answer in question.answers"
        :key="answer.id"
        :class="{
          'bg-green-50 dark:bg-green-900/30 ring-1 ring-green-400': showCorrectAnswer && answer.isCorrect,
        }"
      >
        <div class="flex items-center justify-between">
          <span>{{ answer.text }}</span>
          <UIcon
            v-if="showCorrectAnswer && answer.isCorrect"
            name="i-lucide-check-circle-2"
            class="text-green-500"
          />
        </div>
      </UCard>
    </div>
  </UCard>
</template>