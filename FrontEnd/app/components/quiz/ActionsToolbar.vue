<script setup lang="ts">
import { useResponsive } from '~/composables/useResponsive'

interface Props {
  isSaving?: boolean
  isSaved?: boolean
}

defineProps<Props>()

const emit = defineEmits<{
  save: []
}>()

const handleSave = () => emit('save')

const { isMobile } = useResponsive()

const getButtonLabel = (label: string) => {
  return isMobile.value ? undefined : label
}
</script>

<template>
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
</template>
