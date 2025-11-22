<script setup lang="ts">
import type { NavigationMenuItem } from '@nuxt/ui'

const items = ref<NavigationMenuItem[][]>([
  [
    {
      label: 'Avaleht',
      icon: 'i-lucide-house',
      to: '/'
    },
    // {
    //   label: 'Õppematerjalid',
    //   icon: 'i-lucide-book-open',
    //   to: '/quiz-sources'
    // },
    {
      label: 'Küsimustikud',
      icon: 'i-lucide-square-check-big',
      to: '/quizzes'
    }
    // {
    //   label: 'Harjutused',
    //   icon: 'i-lucide-list',
    //   to: '/exercises'
    // },
    // {
    //   label: 'Lisa harjutus',
    //   icon: 'i-lucide-pencil',
    //   to: '/add-exercise'
    // }
  ]
])
</script>

<template>
  <UNavigationMenu
    orientation="vertical"
    color="neutral"
    :items="items"
    class="w-full"
    :ui="{ item: 'pb-1' }"
    tooltip
    popover
  />
</template>
