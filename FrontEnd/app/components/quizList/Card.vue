<script setup lang="ts">
import type { Quiz } from '~/types/Quiz'

const props = defineProps<{
  quiz: Quiz
}>()

const emit = defineEmits<{
  (e: 'select', quiz: Quiz): void
}>()

function handleClick() {
  emit('select', props.quiz)
}
</script>

<template>
  <UCard
    variant="subtle"
    class="mb-2"
    :ui="{ header: 'flex justify-between' }"
    @click="handleClick"
  >
    <template #header>
      <span>
        <h3 class="font-medium">{{ quiz.title }}</h3>
        <div class="mt-1 text-sm text-default/70">
          Küsimusi: {{ quiz.questions?.length || 0 }}
        </div>
      </span>

      <ULink
        :to="`/quizzes/${quiz.id}`"
        class="text-primary no-underline flex items-center gap-1"
      >
        <span>View</span>
        <UIcon name="i-lucide-chevron-right" />
      </ULink>
    </template>
  </UCard>
</template>
