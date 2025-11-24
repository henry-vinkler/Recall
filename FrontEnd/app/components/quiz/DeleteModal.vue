<script setup lang="ts">
import type { Quiz } from '~/types/Quiz'
import { useQuizStore } from '~/stores/quizStore'

const props = defineProps<{
  quiz: Quiz
}>()

const open = defineModel<boolean>('open')
const quizStore = useQuizStore()

const handleDeleteQuiz = async () => {
  if (!props.quiz.id) return
  await quizStore.deleteQuiz(props.quiz.id)
  open.value = false
}
</script>

<template>
  <UModal
    v-model:open="open"
    :title="`Kustuta küsimustik '${quiz.title}'`"
    description="Kas oled kindel, et soovid selle küsimustiku kustutada? Seda tegevust ei saa tagasi võtta."
    :ui="{ title: 'pr-12' }"
  >
    <template #body>
      <div class="flex gap-4 mt-4">
        <UButton
          label="Kustuta"
          icon="i-lucide-trash-2"
          color="error"
          size="md"
          @click="handleDeleteQuiz"
        />
        <UButton
          label="Tühista"
          variant="outline"
          color="neutral"
          @click="open = false"
        />
      </div>
    </template>
  </UModal>
</template>
