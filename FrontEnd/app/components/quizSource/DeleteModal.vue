<script setup lang="ts">
const { deleteQuizSource } = useQuizSourceStore()
defineProps<{
  quizSource: QuizSource
}>()

const open = ref(false)

async function onSubmit(id: string) {
  await deleteQuizSource(id)
  await navigateTo('/dashboard')
  open.value = false
}
</script>

<template>
  <UModal
    v-model:open="open"
    :title="`Delete ${quizSource?.title}`"
    description="Are you sure you want to delete this source?"
    :ui="{ title: 'pr-12' }"
  >
    <slot />

    <template #body>
      <div class="flex gap-4 mt-4">
        <UButton
          label="Kustuta"
          :icon="'i-lucide-trash-2'"
          color="error"
          size="md"
          @click="onSubmit(quizSource.id)"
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
