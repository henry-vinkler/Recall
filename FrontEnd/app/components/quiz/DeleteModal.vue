<script setup lang="ts">
const props = defineProps<{
  quizId: string
  quizTitle: string
}>()

const emit = defineEmits<{
  confirm: []
}>()

const open = defineModel<boolean>('open', { default: false })

function onConfirm() {
  emit('confirm')
  open.value = false
}
</script>

<template>
  <UModal
    v-model:open="open"
    :title="`Kustuta: ${quizTitle}`"
    description="Kas oled kindel, et soovid selle küsimustiku kustutada?"
    :ui="{ body: 'pt-0', header: 'pb-2 border-b-0', title: 'pr-8' }"
  >
    <template #body>
      <div class="flex gap-3">
        <UButton
          label="Kustuta"
          icon="i-lucide-trash-2"
          color="error"
          @click="onConfirm"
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
