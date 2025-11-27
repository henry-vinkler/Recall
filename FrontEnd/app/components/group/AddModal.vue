<script setup lang="ts">
const isOpen = defineModel<boolean>('open')
</script>

<template>
  <UModal
    v-model:open="isOpen"
    title="Lisa uus grupp"
    description="Lisa uus grupp."
    :ui="{ content: 'h-full xl:min-w-1/2 md:min-w-2/3' }"
  >
    <template #body>
      <div class="p-4">
        <p>Siin tuleb grupi lisamise vorm.</p>
      </div>
    </template>
  </UModal>
</template>
