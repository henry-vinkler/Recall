<script setup lang="ts">
defineEmits<{
  'generate-quiz': []
}>()
</script>

<template>
  <UCard
    variant="soft"
    class="flex flex-col justify-center h-full py-8"
    :ui="{
      body: 'flex flex-col items-center gap-2 md:gap-4 justify-center h-full'
    }"
  >
    <UIcon
      name="i-lucide-brain-circuit"
      class="text-4xl text-gray-400"
    />
    <h3 class="font-medium">Küsimused puuduvad</h3>
    <UButton
      size="lg"
      class="mt-2"
      icon="i-lucide-sparkles"
      @click="$emit('generate-quiz')"
    >
      Genereeri küsimused
    </UButton>
  </UCard>
</template>
