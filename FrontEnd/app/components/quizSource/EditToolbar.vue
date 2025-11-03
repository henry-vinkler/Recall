<script setup lang="ts">
import type { QuizSource } from '~/types/QuizSource'
import { useResponsive } from '~/composables/useResponsive'

interface Props {
  quizSource?: QuizSource
  isEditingDisabled: boolean
}

defineProps<Props>()

const emit = defineEmits<{
  'toggle-editing': []
  'submit': []
}>()

const handleToggleEditing = () => emit('toggle-editing')
const handleSubmit = () => emit('submit')
const { isMobile } = useResponsive()

const getButtonLabel = (label: string) => {
  return isMobile.value ? undefined : label
}
</script>

<template>
  <div
    v-if="quizSource"
    class="flex self-end gap-2"
  >
    <QuizSourceDeleteModal :quiz-source="quizSource">
      <UButton
        :label="getButtonLabel('Kustuta')"
        icon="i-lucide-trash-2"
        variant="ghost"
        color="neutral"
        :size="isMobile ? 'md' : 'sm'"
        class="rounded-full"
      />
    </QuizSourceDeleteModal>
    <UButton
      :label="getButtonLabel(isEditingDisabled ? 'Muuda' : 'Tühista')"
      :icon="isEditingDisabled ? 'i-lucide-edit-2' : 'i-lucide-x'"
      :variant="isEditingDisabled ? 'ghost' : 'outline'"
      :color="isEditingDisabled ? 'neutral' : 'neutral'"
      :size="isMobile ? 'md' : 'sm'"
      class="rounded-full"
      @click="handleToggleEditing"
    />
    <UButton
      :label="getButtonLabel('Salvesta')"
      icon="i-lucide-save"
      :size="isMobile ? 'md' : 'sm'"
      :variant="isEditingDisabled ? 'subtle' : 'solid'"
      :color="isEditingDisabled ? 'neutral' : 'primary'"
      :disabled="isEditingDisabled"
      class="w-fit justify-center rounded-full"
      @click="handleSubmit"
    />
  </div>
</template>
