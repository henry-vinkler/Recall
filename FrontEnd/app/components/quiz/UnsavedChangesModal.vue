<script setup lang="ts">
interface Props {
  isSaving?: boolean
}

defineProps<Props>()

const isOpen = defineModel<boolean>('open', { default: false })

const emit = defineEmits<{
  save: []
  discard: []
  cancel: []
}>()

const handleSave = () => {
  emit('save')
}

const handleDiscard = () => {
  emit('discard')
}

const handleCancel = () => {
  emit('cancel')
}
</script>

<template>
  <UModal
    v-model:open="isOpen"
    prevent-close
    title="Salvestamata muudatused"
    description="Sul on salvestamata muudatused küsimustikus. Mida soovid teha?"
  >
    <template #body>
      <div class="flex justify-end gap-3 mt-4">
        <UButton
          label="Tühista"
          color="neutral"
          variant="ghost"
          @click="handleCancel"
        />
        <UButton
          label="Ära salvesta"
          color="neutral"
          variant="outline"
          @click="handleDiscard"
        />
        <UButton
          label="Salvesta"
          color="primary"
          :loading="isSaving"
          @click="handleSave"
        />
      </div>
    </template>
  </UModal>
</template>
