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
    :ui="{
      header: 'border-b-0 pb-0 -mb-4',
      body: 'sm:pb-3'
    }"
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
        <span class="sm:opacity-0 sm:group-hover:opacity-100 transition-opacity">
          <UButton
            variant="ghost"
            size="md"
            color="neutral"
            icon="i-lucide-trash-2"
            class="transition-opacity text-muted rounded-full"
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
        </span>
      </h3>
    </template>

    <div class="space-y-2">
      <div
        v-for="answer in question.answers"
        :key="answer.id"
        class="flex items-center"
      >
        <UTextarea
          :model-value="answer.text"
          autoresize
          :rows="1"
          variant="outline"
          color="neutral"
          :ui="{
            base: `px-2 py-1.5 ring-0 hover:ring-1 hover:ring-neutral-600 focus-visible:ring-0 ${answer.isCorrect ? 'bg-success/5' : ''} transition-transform`,
            trailing: 'pr-0'
          }"
          :class="[
            'flex-1 resize-none outline-none',
            { 'bg-success/10 ring rounded-md ring-success': answer.isCorrect }
          ]"
          @update:model-value="setAnswerText(answer.id!, $event)"
        >
          <template #trailing>
            <UButton
              class="rounded-full self-center"
              variant="link"
              size="lg"
              :icon="answer.isCorrect ? 'i-lucide-check-circle-2' : 'i-lucide-circle'"
              :color="answer.isCorrect ? 'success' : 'neutral'"
              :aria-pressed="answer.isCorrect"
              @click="toggleAnswerCorrect(answer.id!)"
            />
          </template>
        </UTextarea>
      </div>
    </div>

    <template #footer>
      <div class="text-sm text-muted mb-2 flex items-center gap-2">
        <UIcon
          name="i-lucide-lightbulb"
          class="size-5"
        />
        Selgitus
      </div>
      <UTextarea
        :model-value="question.explanation || ''"
        autoresize
        :rows="1"
        variant="none"
        :ui="{ base: 'px-2 py-1.5 hover:ring-1 ring-neutral-600' }"
        class="w-full"
        placeholder="Lisa siia selgitus..."
        @update:model-value="setExplanation($event)"
      />
    </template>
  </UCard>
</template>
