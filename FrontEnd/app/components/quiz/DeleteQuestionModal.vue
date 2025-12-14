<script setup lang="ts">
const open = defineModel<boolean>('open')
defineProps<{
  question: Question | null
}>()

const emit = defineEmits<{
  confirm: []
}>()

const handleConfirm = () => {
  emit('confirm')
  open.value = false
}

const handleCancel = () => {
  open.value = false
}
</script>

<template>
  <UModal
    v-model:open="open"
    title="Kustuta küsimus"
    :description="
      'Kas oled kindel, et soovid kustutada küsimuse „'
        + question?.text
        + '“. Seda tegevust ei saa tagasi võtta.'
    "
  >
    <template #body>
      <div class="flex gap-4 mt-4">
        <UButton
          label="Kustuta"
          icon="i-lucide-trash-2"
          color="error"
          size="md"
          @click="handleConfirm"
        />
        <UButton
          label="Tühista"
          variant="outline"
          color="neutral"
          @click="handleCancel"
        />
      </div>
    </template>
  </UModal>
</template>
