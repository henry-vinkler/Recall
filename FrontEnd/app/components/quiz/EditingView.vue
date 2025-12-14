<script setup lang="ts">
import Draggable from 'vuedraggable'
import { useQuizStore } from '~/stores/quizStore'

const quizStore = useQuizStore()
const { currentQuiz } = storeToRefs(quizStore)
const { addQuestion, deleteQuestion, reorderQuestions } = quizStore

const questionCards = new Map()

const setQuestionCardRef = (el: Element | ComponentPublicInstance | null, id: string) => {
  if (el) {
    questionCards.set(id, el)
  } else {
    questionCards.delete(id)
  }
}

const handleUpdateQuizTitle = (newTitle: string) => {
  if (currentQuiz.value) {
    currentQuiz.value.title = newTitle
  }
}

const handleUpdateQuestion = (updatedQuestion: Question | undefined, index: number) => {
  if (currentQuiz.value && updatedQuestion) {
    currentQuiz.value.questions.splice(index, 1, updatedQuestion)
  }
}

const questions = computed({
  get: () => currentQuiz.value?.questions ?? [],
  set: val => {
    if (!currentQuiz.value) return
    currentQuiz.value.questions = val
  }
})

const handleAddQuestion = async () => {
  const questionId = addQuestion()
  if (!questionId) return

  await nextTick()
  const card = questionCards.get(questionId)
  if (card) {
    card.focusTitle?.()
    card.$el?.scrollIntoView?.({ behavior: 'smooth', block: 'center' })
  }
}

const questionToDelete = ref<Question | null>(null)

const requestDeleteQuestion = (question: Question) => {
  questionToDelete.value = question
}

const confirmDeleteQuestion = () => {
  if (!questionToDelete.value) return
  deleteQuestion(questionToDelete.value.id)
  questionToDelete.value = null
}
</script>

<template>
  <div class="mt-2.5 mb-0.5 text-sm text-muted">Küsimustik</div>
  <h2 class="text-xl font-semibold">
    <UTextarea
      :model-value="currentQuiz?.title"
      autoresize
      :rows="1"
      variant="ghost"
      :ui="{ base: 'text-xl font-semibold' }"
      class="w-full"
      placeholder="Sisesta pealkiri..."
      @update:model-value="handleUpdateQuizTitle($event)"
    />
  </h2>

  <div class="mt-5 mb-2 text-sm text-muted">Küsimused</div>

  <div class="flex-1 min-h-0 h-full overflow-y-auto">
    <ClientOnly>
      <Draggable
        v-model="questions"
        item-key="id"
        handle=".question-drag-handle"
        ghost-class="opacity-50"
        @change="reorderQuestions"
      >
        <template #item="{ element, index }">
          <div class="mb-2">
            <QuizQuestionCard
              :ref="el => setQuestionCardRef(el, element.id)"
              :question="element"
              :question-number="index + 1"
              @update:question="handleUpdateQuestion($event, index)"
              @delete="requestDeleteQuestion(element)"
            />
          </div>
        </template>
      </Draggable>
    </ClientOnly>

    <UButton
      label="Uus küsimus"
      variant="ghost"
      icon="i-heroicons-plus"
      class="mb-4"
      block
      @click="handleAddQuestion"
    />
  </div>

  <QuizDeleteQuestionModal
    :open="!!questionToDelete"
    :question="questionToDelete"
    @update:open="
      val => {
        if (!val) questionToDelete = null
      }
    "
    @confirm="confirmDeleteQuestion"
  />
</template>
