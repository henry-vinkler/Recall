<script setup lang="ts">
interface Props {
  quiz: Quiz | null
}

const props = defineProps<Props>()

const emit = defineEmits<{
  startQuizAttempt: []
}>()

function handleStart() {
  if (props.quiz?.id) {
    emit('startQuizAttempt')
  }
}
</script>

<template>
  <UPageCard
    v-if="quiz"
    variant="soft"
    :ui="{ body: 'h-full mb-4' }"
  >
    <template #header>
      <h3 class="font-bold">{{ quiz.title }}</h3>
    </template>

    <template #body>
      <div class="text-sm text-muted mb-1">Kategooria</div>
      <p class="mb-4">{{ quiz.category || 'Kategooria puudub' }}</p>
      <div class="text-sm text-muted mb-1">Kirjeldus</div>
      <p class="mb-4">Kirjeldus puudub</p>

      <div class="text-sm text-muted mb-2">Küsimused</div>
      <div class="space-y-2">
        <div
          v-for="(question, index) in quiz.questions"
          :key="question.id"
          class="flex gap-2"
        >
          <span>{{ index + 1 }}.</span>
          <span>{{ question.text }}</span>
        </div>
      </div>
    </template>

    <template #footer>
      <UButton
        label="Alusta"
        color="primary"
        icon="i-lucide-play"
        @click="handleStart"
      />
    </template>
  </UPageCard>
</template>
