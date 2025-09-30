<script setup lang="ts">
const items = [
  {
    label: 'Lisa harjutus',
    icon: 'i-lucide-plus',
    to: '/'

  }
]
</script>

<template>
  <UColorModeButton />

  <UDropdownMenu :items="items" size="lg">
    <UButton icon="i-lucide-plus" size="md" class="rounded-full" />
  </UDropdownMenu>
</template>
