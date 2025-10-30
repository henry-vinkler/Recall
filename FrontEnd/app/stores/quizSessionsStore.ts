import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'
import type { Quiz } from '~/types/Quiz'
import type { Question } from '~/types/Question'
import type { Answer } from '~/types/Answer'

<<<<<<< HEAD
type AnswerOptionDto = {
  answerId: string
  label: string
  text: string
}

type QuestionDto = {
  questionId: string
  text: string
  options: AnswerOptionDto[]
}

type QuizDto = {
  quizId: string
  title: string
  questions: QuestionDto[]
}

type CheckAnswerRequest = {
  questionId: string
  answerId: string
}
=======
type AnswerOptionDto = { id: string; label: string; text: string }
type QuestionDto = { id: string; text: string; options: AnswerOptionDto[] }
type QuizDto = { id: string; title: string; questions: QuestionDto[] }

type CheckAnswerRequest = { id: string; answerId: string }
>>>>>>> a2fef75 (fix: Issue-related code adjusted to the merge request comments)
type CheckAnswerResponse = { correct: boolean }

export const useQuizSessionsStore = defineStore('quizSessions', () => {
  const { customFetch } = useApi()

  const quiz = ref<Quiz | null>(null)
  const quizId = ref<string | null>(null)

  const index = ref(0)
  const selectedId = ref<string | null>(null)
  const submitted = ref(false)
  const wasCorrect = ref<boolean | null>(null)
  const score = ref(0)

  const loading = ref(false)
  const error = ref<string | null>(null)

  const questions = computed<Question[]>(() => quiz.value?.questions ?? [])
  const current = computed<Question | null>(() => questions.value[index.value] ?? null)
  const progressLabel = computed(
    () => `${Math.min(index.value, questions.value.length)}/${questions.value.length}`
  )

  const canSubmit = computed(() => selectedId.value !== null && !submitted.value)
  const canGoNext = computed(() => submitted.value)

  function labelFor(idx: number) {
    return ['A', 'B', 'C', 'D'][idx] ?? ''
  }

  type PageColor =
    | 'primary'
    | 'secondary'
    | 'success'
    | 'info'
    | 'warning'
    | 'error'
    | 'neutral'
    | undefined

  function highlightColor(answerId: string): PageColor {
    if (!submitted.value) return selectedId.value === answerId ? 'primary' : undefined
    if (selectedId.value === answerId && wasCorrect.value === true) return 'success'
    if (selectedId.value === answerId && wasCorrect.value === false) return 'error'
    return undefined
  }

  const primaryLabel = computed(() =>
    !submitted.value
      ? 'Kontrolli vastust'
      : index.value < questions.value.length - 1
        ? 'Järgmine küsimus'
        : 'Lõpeta'
  )

  async function loadByQuizId(id: string) {
    loading.value = true
    error.value = null
    try {
      const dto = await customFetch<QuizDto>(`/Quiz/${id}/take`)

      const mapped: Quiz = {
        id: dto.id,
        title: dto.title,
        slug: '',
        quizSourceId: '',
        createdAt: undefined,
        updatedAt: undefined,
        questions: dto.questions.map<Question>(q => ({
          id: q.id,
          text: q.text,
          answers: q.options.map<Answer>(opt => ({
            id: opt.id,
            text: opt.text,
            isCorrect: false,
            questionId: q.id
          }))
        }))
      }

      quiz.value = mapped
      quizId.value = id

      index.value = 0
      selectedId.value = null
      submitted.value = false
      wasCorrect.value = null
      score.value = 0
    } catch (e: unknown) {
      error.value = e instanceof Error ? e.message : 'Viga küsimuste laadimisel'
    } finally {
      loading.value = false
    }
  }

  function selectAnswer(id: string) {
    if (submitted.value) return
    selectedId.value = id
  }

  async function submitOrNext() {
    const q = current.value
    const id = quizId.value
    if (!q?.id || !id) return

    if (!submitted.value) {
      if (!selectedId.value) return
      try {
        const body: CheckAnswerRequest = { id: q.id, answerId: selectedId.value }
        const res = await customFetch<CheckAnswerResponse>(`/Quiz/${id}/check`, {
          method: 'POST',
          body
        })
        wasCorrect.value = res.correct
        if (res.correct) score.value++
        submitted.value = true
      } catch (e: unknown) {
        error.value =
          e instanceof Error ? e.message : 'Serveri viga vastuse kontrollimisel'
      }
    } else {
      if (index.value < questions.value.length - 1) {
        index.value++
        selectedId.value = null
        submitted.value = false
        wasCorrect.value = null
      } else {
        // summary
      }
    }
  }

  return {
    // data
    quiz,
    // ui state
    index,
    selectedId,
    submitted,
    wasCorrect,
    score,
    loading,
    error,
    // derived
    questions,
    current,
    progressLabel,
    canSubmit,
    canGoNext,
    primaryLabel,
    // helpers
    labelFor,
    highlightColor,
    // actions
    loadByQuizId,
    selectAnswer,
    submitOrNext
  }
})
