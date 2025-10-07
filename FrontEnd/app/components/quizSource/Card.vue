<script setup lang="ts">
interface QuizSourceCardProps {
  quizSource: QuizSource
  isFocused?: boolean
}

interface Emits {
  (
    event: 'quizSource-select' | 'quizSource-delete' | 'quizSource-share',
    quizSource: QuizSource
  ): void
}

const props = withDefaults(defineProps<QuizSourceCardProps>(), {
  isFocused: false
})

const emit = defineEmits<Emits>()

const handleCardClick = () => {
  emit('quizSource-select', props.quizSource)
}

const handleDeleteClick = (event: Event) => {
  event.stopPropagation()
  emit('quizSource-delete', props.quizSource)
}

const handleShareClick = (event: Event) => {
  event.stopPropagation()
  emit('quizSource-share', props.quizSource)
}
</script>

<template>
  <UCard
    variant="subtle"
    :class="[
      isFocused ? 'ring-primary' : '',
      'hover:cursor-pointer hover:bg-default-500 transition-colors duration-200',
      'mb-2 m-0.5'
    ]"
    :ui="{ header: 'flex justify-between' }"
    @click="handleCardClick"
  >
    <template #header>
      <span>
        <h3>{{ quizSource.title }}</h3>
        <div class="mt-1 text-sm font-normal text-default/70">Aadu 25/09/22</div>
      </span>
      <div class="flex gap-2 self-baseline">
        <span label="Delete" @click="handleDeleteClick">
          <UButton
            icon="i-lucide-trash-2"
            variant="ghost"
            color="neutral"
            size="md"
            class="rounded-full"
          />
        </span>
        <span label="Share" @click="handleShareClick">
          <UButton
            icon="i-lucide-share-2"
            variant="ghost"
            color="neutral"
            size="md"
            class="rounded-full"
          />
        </span>
      </div>
    </template>

    <!-- {{ document.title }} -->
  </UCard>
</template>
