<script setup lang="ts">
import type { Question } from '~/types/Question'

interface Props {
  question: Question
  questionNumber: number
}

const props = defineProps<Props>()

const selectedAnswer = ref<number | null>(null)

const selectAnswer = (answerId: number) => {
  selectedAnswer.value = answerId
}

</script>

<template>
  <UCard class="mb-4">
    <template #header>
      <h3 class="text-lg font-medium">
        {{ questionNumber }}. {{ question.text }}
      </h3>
    </template>

    <div class="space-y-2">
      <div
        v-for="answer in question.answers"
        :key="answer.id"
        class="cursor-pointer"
        @click="selectAnswer(answer.id)"
      >
        <UCard
          :class="{
            'ring-2 ring-blue-500': selectedAnswer === answer.id,
            'hover:bg-gray-50': selectedAnswer !== answer.id
          }"
          class="transition-all"
        >
          <div class="flex items-center justify-between">
            <span>{{ answer.text }}</span>
            <UIcon
              v-if="selectedAnswer === answer.id"
              name="i-lucide-check"
              class="text-blue-600"
            />
          </div>
        </UCard>
      </div>
    </div>
  </UCard>
</template>