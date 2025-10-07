<script setup lang="ts">
import { storeToRefs } from 'pinia'

defineProps<{ title: string }>()

const { deleteQuizSource } = useQuizSourceStore()
const { quizSources } = storeToRefs(useQuizSourceStore())
const isDeleteModalOpen = ref(false)
const isShareModalOpen = ref(false)
const focusedCardId = ref()
const selectedQuizSource = ref<QuizSource>()

const handleCardClick = (quizSource: QuizSource) => {
  focusedCardId.value = quizSource.slug
}

const handleDeleteClick = (quizSource: QuizSource) => {
  selectedQuizSource.value = quizSource
  isDeleteModalOpen.value = true
}

const handleShareClick = (quizSource: QuizSource) => {
  selectedQuizSource.value = quizSource
  isShareModalOpen.value = true
}
</script>

<template>
  <div class="flex flex-col h-full">
    <UCard
      v-if="quizSources.length === 0"
      variant="soft"
      class="flex flex-col justify-center flex-1"
      :ui="{ body: 'flex flex-col items-center gap-4 justify-center h-full' }"
    >
      <template #default>
        <h2 class="font-medium">No quiz sources available</h2>
        <QuizSourceAddModal />
      </template>
    </UCard>

    <div v-else class="flex flex-col gap-4 h-full overflow-y-auto">
      <div v-for="quizSource in quizSources" :key="quizSource.id" class="w-full">
        <QuizSourceCard
          :quiz-source="quizSource"
          :is-focused="quizSource.slug === focusedCardId"
          @quiz-source-select="handleCardClick"
          @quiz-source-delete="handleDeleteClick"
          @quiz-source-share="handleShareClick"
        />
      </div>
    </div>
  </div>

  <UModal
    v-model:open="isDeleteModalOpen"
    title="Delete exercise"
    description="Are you sure you want to delete this exercise?"
  >
    <template #body>
      <div v-if="selectedQuizSource">
        {{ selectedQuizSource.content }}
        <div class="flex gap-4 mt-4">
          <UButton
            label="Kustuta"
            icon="i-lucide-trash-2"
            color="error"
            size="md"
            @click="
              () => {
                deleteQuizSource(selectedQuizSource!.id)
                isDeleteModalOpen = false
              }
            "
          />
          <UButton
            label="Tühista"
            variant="outline"
            color="neutral"
            @click="isDeleteModalOpen = false"
          />
        </div>
      </div>
    </template>
  </UModal>

  <UModal
    v-model:open="isShareModalOpen"
    title="Share Exercise"
    description="Exercise details"
  >
    <template #body>
      <div v-if="selectedQuizSource" class="p-4">
        {{ selectedQuizSource.content }}
      </div>
    </template>
  </UModal>
</template>
