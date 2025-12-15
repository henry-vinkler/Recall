<script setup lang="ts">
import type { NavigationMenuItem } from '@nuxt/ui'

const items = ref<NavigationMenuItem[][]>([
  [
    {
      label: 'Avaleht',
      icon: 'i-lucide-house',
      to: '/dashboard'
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
    },
    {
      label: 'Rühmad',
      icon: 'i-lucide-users',
      to: '/groups'
    }
  ]
])
</script>

<template>
  <UNavigationMenu
    orientation="vertical"
    color="neutral"
    :items="items"
    class="w-full"
    :ui="{
      item: ' pb-1',
      link: 'text-xl sm:text-sm',
      linkLeadingIcon: 'size-6 sm:size-5 mr-2 sm:mr-1'
    }"
    tooltip
    popover
  />
</template>
