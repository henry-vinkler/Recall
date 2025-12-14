<script setup lang="ts">
interface Props {
  question: Question
  questionNumber: number
}

const _props = withDefaults(defineProps<Props>(), {})

const questionModel = defineModel<Question>('question')
const emit = defineEmits<{
  delete: []
}>()

function setQuestionText(newText: string) {
  if (!questionModel.value) return
  questionModel.value = { ...questionModel.value, text: newText }
}

function setExplanation(newExplanation: string) {
  if (!questionModel.value) return
  questionModel.value = { ...questionModel.value, explanation: newExplanation }
}

function setAnswerText(answerId: string, newText: string) {
  if (!questionModel.value) return
  const updatedAnswers = questionModel.value.answers.map(answer =>
    answer.id === answerId ? { ...answer, text: newText } : answer
  )
  questionModel.value = { ...questionModel.value, answers: updatedAnswers }
}

function toggleAnswerCorrect(answerId: string) {
  if (!questionModel.value) return
  const clickedAnswer = questionModel.value.answers.find(a => a.id === answerId)
  if (!clickedAnswer) return

  const updatedAnswers = questionModel.value.answers.map(answer =>
    answer.id === answerId
      ? { ...answer, isCorrect: true }
      : { ...answer, isCorrect: false }
  )
  questionModel.value = { ...questionModel.value, answers: updatedAnswers }
}

const titleInput = ref()

function focusTitle() {
  if (titleInput.value?.$el?.querySelector) {
    const el = titleInput.value.$el.querySelector('textarea')
    if (el) el.focus()
  }
}

defineExpose({
  focusTitle
})
</script>

<template>
  <UCard
    class="outline-none mb-4 group"
    variant="soft"
    :ui="{ header: 'border-b-0 pb-0 -mb-2' }"
  >
    <template #header>
      <h3 class="text-lg font-medium flex items-start gap-1">
        {{ questionNumber }}.
        <UTextarea
          ref="titleInput"
          :model-value="question.text"
          autoresize
          :rows="1"
          variant="none"
          :ui="{ base: 'text-lg font-medium p-0' }"
          class="flex-1 p-0 resize-none outline-none group-hover:border-gray-200"
          @update:model-value="setQuestionText($event)"
        />
        <UButton
          variant="ghost"
          color="neutral"
          icon="i-lucide-trash-2"
          class="sm:opacity-0 sm:group-hover:opacity-100 transition-opacity text-muted rounded-full"
          @click="emit('delete')"
        />
        <UButton
          variant="link"
          color="neutral"
          class="question-drag-handle cursor-grab text-muted hover:text-default -mr-3 sm:-mr-4"
        >
          <UIcon
            name="i-lucide-grip-vertical"
            class="size-5"
          />
        </UButton>
      </h3>
    </template>

    <div class="space-y-2">
      <UCard
        v-for="answer in question.answers"
        :key="answer.id"
        class="transition-transform hover:outline-1 hover:outline-gray-300"
        :class="{
          'bg-green-50 dark:bg-green-900/30 ring-1 ring-green-400': answer.isCorrect
        }"
        :ui="{ body: 'py-3 sm:py-3' }"
      >
        <div class="flex items-center justify-between gap-2">
          <UTextarea
            :model-value="answer.text"
            autoresize
            :rows="1"
            variant="none"
            :ui="{ base: 'text-m p-1' }"
            class="flex-1 p-0 resize-none outline-none"
            @update:model-value="setAnswerText(answer.id!, $event)"
          />
          <UButton
            class="group rounded-full p-0"
            variant="link"
            :color="answer.isCorrect ? 'success' : 'neutral'"
            :aria-pressed="answer.isCorrect"
            @click="toggleAnswerCorrect(answer.id!)"
          >
            <UIcon
              :name="answer.isCorrect ? 'i-lucide-check-circle-2' : 'i-lucide-circle'"
              class="size-6 transition-transform"
            />
          </UButton>
        </div>
      </UCard>
    </div>

    <template #footer>
      <div class="pt-2">
        <div class="text-sm text-muted mb-2 flex items-center gap-2">
          <UIcon
            name="i-lucide-lightbulb"
            class="size-5"
          />
          Selgitus
        </div>
        <UCard
          class="transition-transform hover:outline-1 hover:outline-gray-300"
          :ui="{ body: 'py-3 sm:py-3' }"
        >
          <UTextarea
            :model-value="question.explanation || ''"
            autoresize
            :rows="1"
            variant="none"
            :ui="{ base: 'text-m p-1' }"
            class="w-full p-0 resize-none outline-none"
            placeholder="Lisa siia selgitus..."
            @update:model-value="setExplanation($event)"
          />
        </UCard>
      </div>
    </template>
  </UCard>
</template>
