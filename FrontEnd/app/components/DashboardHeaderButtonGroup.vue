<script setup lang="ts">
import type { DropdownMenuItem } from '@nuxt/ui'

interface Props {
  items: DropdownMenuItem[][]
}

defineProps<Props>()
</script>

<template>
  <UDropdownMenu
    :items="items"
    :ui="{
      item: 'text-xl sm:text-sm',
      label: 'text-lg sm:text-sm text-muted',
      itemLeadingIcon: 'mr-2 size-6 sm:size-5'
    }"
  >
    <UButton
      icon="i-lucide-plus"
      size="lg"
      class="rounded-full"
    />
  </UDropdownMenu>
</template>
