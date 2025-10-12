<script setup lang="ts">
import type { Quiz } from '~/types/Quiz'

interface Props {
  quiz: Quiz
}

const props = defineProps<Props>()
</script>

<template>
  <div class="h-full flex flex-col">
    <!-- Quiz Header -->
    <div class="mb-4 p-4 border-b border-gray-200">
      <h2 class="text-xl font-semibold mb-2">{{ quiz.title }}</h2>
      <span class="text-sm text-gray-600">
        {{ quiz.questions.length }} küsimust
      </span>
    </div>

    <!-- Questions List -->
    <div class="flex-1 overflow-y-auto px-4">
      <QuizQuestionCard
        v-for="(question, index) in quiz.questions"
        :key="question.id"
        :question="question"
        :question-number="index + 1"
      />
    </div>
  </div>
</template>