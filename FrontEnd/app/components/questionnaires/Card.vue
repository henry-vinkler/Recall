<script setup lang="ts">
import type { Questionnaire } from '~/types/Questionnaire'

const props = defineProps<{
  questionnaire: Questionnaire
}>()

const emit = defineEmits<{
  (e: 'select', questionnaire: Questionnaire): void
}>()

function handleClick() {
  emit('select', props.questionnaire)
}
</script>

<template>
  <UCard
    variant="subtle"
    class="mb-2"
    :ui="{ header: 'flex justify-between' }"
    @click="handleClick"
  >
    <template #header>
      <span>
        <h3 class="font-medium">{{ questionnaire.title }}</h3>
        <div class="mt-1 text-sm text-default/70">
          {{ questionnaire.description }}
        </div>
      </span>

      <ULink
        :to="`/questionnaires/${questionnaire.id}`"
        class="text-primary no-underline flex items-center gap-1"
      >
        <span>View</span>
        <UIcon name="i-lucide-chevron-right" />
      </ULink>
    </template>
  </UCard>
</template>
