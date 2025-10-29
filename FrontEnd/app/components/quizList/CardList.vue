<script setup lang="ts">
import { storeToRefs } from 'pinia'
import type { Quiz } from '~/types/Quiz'
import { useQuizStore } from '~/stores/quizStore'
import Card from '~/components/quizList/Card.vue'

const store = useQuizStore()
const { quizzes } = storeToRefs(store)

function onSelect(q: Quiz) {
  navigateTo(`/quizzes/${q.id}`)
}
</script>

<template>
  <div class="flex flex-col h-full overflow-y-auto">
    <UCard
      v-if="quizzes.length === 0"
      variant="soft"
      class="flex-1"
      :ui="{ body: 'flex items-center justify-center h-full' }"
    >
      <h2 class="font-medium">No quizzes available</h2>
    </UCard>

    <div
      v-else
      class="flex flex-col"
    >
      <Card
        v-for="q in quizzes"
        :key="q.id"
        :quiz="q"
        @select="onSelect"
      />
    </div>
  </div>
</template>
