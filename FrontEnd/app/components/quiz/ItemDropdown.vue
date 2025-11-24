<script setup lang="ts">
import type { DropdownMenuItem } from '@nuxt/ui'
import type { Quiz } from '~/types/Quiz'

const props = defineProps<{
  quiz: Quiz
}>()

const isDeleteOpen = ref(false)

const items: DropdownMenuItem[][] = [
  [
    {
      label: 'Kustuta',
      icon: 'i-lucide-trash-2',
      color: 'error',
      onSelect: () => {
        isDeleteOpen.value = true
      }
    }
  ]
]
</script>

<template>
  <div
    class="ml-auto flex-shrink-0"
    @click.stop
  >
    <UDropdownMenu
      :items="items"
      :content="{ align: 'end', side: 'bottom', collisionPadding: 8 }"
    >
      <UButton
        icon="i-lucide-more-vertical"
        variant="link"
        color="neutral"
        size="sm"
        aria-label="Küsimustiku toimingud"
        class="rounded-full text-muted hover:text-default -mr-2"
      />
    </UDropdownMenu>

    <QuizDeleteModal
      v-model:open="isDeleteOpen"
      :quiz="props.quiz"
    />
  </div>
</template>
