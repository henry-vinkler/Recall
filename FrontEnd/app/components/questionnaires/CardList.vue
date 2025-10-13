<script setup lang="ts">
import { storeToRefs } from 'pinia'
import type { Questionnaire } from '~/types/Questionnaire'

const store = useQuestionnaireStore()
const { items } = storeToRefs(store)

function onSelect(q: Questionnaire) {
  navigateTo(`/questionnaires/${q.id}`)
}
</script>

<template>
  <div class="flex flex-col h-full overflow-y-auto">
    <UCard
      v-if="items.length === 0"
      variant="soft"
      class="flex-1"
      :ui="{ body: 'flex items-center justify-center h-full' }"
    >
      <h2 class="font-medium">No questionnaires available</h2>
    </UCard>

    <div v-else class="flex flex-col">
      <QuestionnairesCard
        v-for="q in items"
        :key="q.id"
        :questionnaire="q"
        @select="onSelect"
      />
    </div>
  </div>
</template>
