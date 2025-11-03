<script setup lang="ts">
import { useResponsive } from '~/composables/useResponsive'

interface Props {
  isSaving?: boolean
  isSaved?: boolean
  isGenerating?: boolean
}

defineProps<Props>()

const emit = defineEmits<{
  save: []
  generate: []
}>()

const handleSave = () => emit('save')
const handleGenerate = () => emit('generate')

const { isMobile } = useResponsive()

const getButtonLabel = (label: string) => {
  return isMobile.value ? undefined : label
}
</script>

<template>
  <span class="flex gap-3">
    <UButton
      :label="getButtonLabel('Salvesta')"
      icon="i-lucide-save"
      :size="isMobile ? 'md' : 'sm'"
      :variant="isSaved ? 'subtle' : 'solid'"
      :color="isSaved ? 'neutral' : 'primary'"
      :loading="isSaving"
      :disabled="isSaved"
      class="rounded-full"
      @click="handleSave"
    />
    <UButton
      :label="getButtonLabel('Genereeri')"
      icon="i-lucide-refresh-cw"
      :size="isMobile ? 'md' : 'sm'"
      color="neutral"
      variant="ghost"
      :loading="isGenerating"
      class="rounded-full"
      @click="handleGenerate"
    />
  </span>
</template>
