import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'
import { ANSWER_LABELS, type AnswerHighlightColor } from '~/constants/quiz'
import type { StartSessionResponse } from '~/types/StartSessionResponse'

export const useQuizSessionsStore = defineStore('quizSessions', () => {
  const { customFetch } = useApi()

  const quiz = ref<QuizSession | null>(null)
  const quizId = ref<string | null>(null)

  const currentQuestionIndex = ref(0)
  const selectedAnswerId = ref<string | null>(null)
  const isSubmitted = ref(false)
  const wasAnswerCorrect = ref<boolean | null>(null)

  const correctAnswersCount = ref(0)

  const isLoading = ref(false)

  const questions = computed<Question[]>(() => quiz.value?.questions ?? [])

  const currentQuestion = computed<Question | null>(
    () => questions.value[currentQuestionIndex.value] ?? null
  )

  const progressLabel = computed(
    () =>
      `${Math.min(currentQuestionIndex.value, questions.value.length)}/${questions.value.length}`
  )

  const canSubmitAnswer = computed(
    () => selectedAnswerId.value !== null && !isSubmitted.value
  )

  const canGoToNext = computed(() => isSubmitted.value)

  const isLastQuestion = computed(
    () => currentQuestionIndex.value >= questions.value.length - 1
  )

  const primaryActionLabel = computed(() => {
    if (!isSubmitted.value) return 'Kontrolli'
    return isLastQuestion.value ? 'Lõpeta' : 'Järgmine'
  })

  function getLabelForIndex(idx: number): string {
    return ANSWER_LABELS[idx] ?? ''
  }

  function getHighlightColor(answerId: string): AnswerHighlightColor {
    if (!isSubmitted.value) {
      return selectedAnswerId.value === answerId ? 'info' : undefined
    }

    const isSelected = selectedAnswerId.value === answerId
    if (isSelected && wasAnswerCorrect.value === true) return 'success'
    if (isSelected && wasAnswerCorrect.value === false) return 'error'

    return undefined
  }

  function resetQuizState() {
    currentQuestionIndex.value = 0
    selectedAnswerId.value = null
    isSubmitted.value = false
    wasAnswerCorrect.value = null
    correctAnswersCount.value = 0
  }

  function resetQuestionState() {
    selectedAnswerId.value = null
    isSubmitted.value = false
    wasAnswerCorrect.value = null
  }

  async function loadByQuizId(id: string) {
    isLoading.value = true

    try {
      const dto = await customFetch<QuizDto>(`/quiz/${id}/take`)

      quiz.value = {
        id: dto.id,
        title: dto.title,
        questions: dto.questions.map<Question>(q => ({
          id: q.id,
          quizId: q.quizId,
          text: q.text,
          answers: q.options.map(opt => ({
            id: opt.id,
            text: opt.text,
            isCorrect: false,
            questionId: q.id
          }))
        }))
      }

      quizId.value = id
      resetQuizState()
    } finally {
      isLoading.value = false
    }
  }

  function selectAnswer(answerId: string) {
    if (isSubmitted.value) return
    selectedAnswerId.value = answerId
  }

  async function submitAnswer() {
    const question = currentQuestion.value
    const id = quizId.value

    if (!question?.id || !id || !selectedAnswerId.value) return
    if (isSubmitted.value) return

    const body: CheckAnswerRequest = {
      questionId: question.id,
      answerId: selectedAnswerId.value
    }

    const response = await customFetch<CheckAnswerResponse>(`quiz/${id}/check-answer`, {
      method: 'POST',
      body
    })

    wasAnswerCorrect.value = response.isCorrect
    if (response.isCorrect) correctAnswersCount.value++
    isSubmitted.value = true
  }

  function goToNextQuestion() {
    if (!isSubmitted.value) return
    if (isLastQuestion.value) return

    currentQuestionIndex.value++
    resetQuestionState()
  }

  function setSession(sessionId: string, createdAt: string) {
    if (!quiz.value) return
    quiz.value.sessionId = sessionId
    quiz.value.sessionStartedAt = createdAt
  }

  async function startSession(quizId: string) {
    const res = await customFetch<StartSessionResponse>('quiz-sessions/start', {
      method: 'POST',
      body: { quizId }
    })

    setSession(res.sessionId, res.createdAt)
  }

  return {
    // State
    quiz,
    currentQuestionIndex,
    selectedAnswerId,
    isSubmitted,
    wasAnswerCorrect,
    correctAnswersCount,
    isLoading,

    // Computed
    questions,
    currentQuestion,
    progressLabel,
    canSubmitAnswer,
    canGoToNext,
    isLastQuestion,
    primaryActionLabel,

    // Helpers
    getLabelForIndex,
    getHighlightColor,

    // Actions
    setSession,
    startSession,
    loadByQuizId,
    selectAnswer,
    submitAnswer,
    goToNextQuestion,
    resetQuizState,
    resetQuestionState
  }
})
