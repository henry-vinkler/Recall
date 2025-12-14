import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'
import { ANSWER_LABELS, type AnswerHighlightColor } from '~/constants/quiz'
import type { QuizSessionSummary } from '~/types/QuizSessionSummary'

export const useQuizSessionsStore = defineStore('quizSessions', () => {
  const { customFetch } = useApi()

  const quiz = ref<Quiz | null>(null)
  const quizSession = ref<QuizSession | null>(null)
  const currentQuestionIndex = ref(0)
  const selectedAnswerId = ref<string | null>(null)
  const isAnswerSubmitted = ref(false)
  const correctAnswerId = ref<string | null>(null)
  const explanation = ref<string | null>(null)
  const correctAnswersCount = ref(0)
  const isLoading = ref(false)

  const summary = ref<QuizSessionSummary | null>(null)

  const questions = computed<Question[]>(() => quiz.value?.questions ?? [])

  const currentQuestion = computed<Question | null>(
    () => questions.value[currentQuestionIndex.value] ?? null
  )

  const progressLabel = computed(
    () =>
      `${Math.min(currentQuestionIndex.value, questions.value.length)}/${questions.value.length}`
  )

  const canSubmitAnswer = computed(
    () => selectedAnswerId.value !== null && !isAnswerSubmitted.value
  )

  const canGoToNext = computed(() => isAnswerSubmitted.value)

  const isLastQuestion = computed(
    () => currentQuestionIndex.value === questions.value.length - 1
  )

  const primaryActionLabel = computed(() => {
    if (!isAnswerSubmitted.value) return 'Kontrolli'
    return isLastQuestion.value ? 'Lõpeta' : 'Järgmine'
  })

  function getLabelForIndex(idx: number): string {
    return ANSWER_LABELS[idx] ?? ''
  }

  function getHighlightColor(answerId: string): AnswerHighlightColor {
    if (!isAnswerSubmitted.value) {
      return selectedAnswerId.value === answerId ? 'info' : undefined
    }

    if (answerId === correctAnswerId.value) {
      return 'success'
    }

    if (answerId !== correctAnswerId.value) {
      return 'error'
    }

    return undefined
  }

  function isAnswerHighlighted(answerId: string): boolean {
    return selectedAnswerId.value === answerId || answerId === correctAnswerId.value
  }

  function isAnswerMuted(answerId: string): boolean {
    if (!isAnswerSubmitted.value) return false
    return answerId !== correctAnswerId.value
  }

  function resetQuizState() {
    currentQuestionIndex.value = 0
    selectedAnswerId.value = null
    isAnswerSubmitted.value = false
    correctAnswersCount.value = 0
  }

  function resetQuestionState() {
    selectedAnswerId.value = null
    isAnswerSubmitted.value = false
    correctAnswerId.value = null
    explanation.value = null
  }

  async function loadByQuizId(id: string) {
    isLoading.value = true

    try {
      const dto = await customFetch<QuizDto>(`/quiz/${id}/take`)

      quiz.value = {
        id: dto.id,
        title: dto.title,
        category: dto.category,
        slug: '',
        questions: dto.questions.map<Question>((q, index) => ({
          id: q.id,
          quizId: dto.id,
          text: q.text,
          orderNo: index,
          answers: q.options.map(opt => ({
            id: opt.id,
            text: opt.text,
            isCorrect: false,
            questionId: q.id
          }))
        })),
        quizSourceId: ''
      }

      resetQuizState()
    } finally {
      isLoading.value = false
    }
  }

  function selectAnswer(answerId: string) {
    if (isAnswerSubmitted.value) return
    selectedAnswerId.value = answerId
  }

  async function submitAnswer() {
    const quizId = currentQuestion.value?.quizId
    const questionId = currentQuestion.value?.id
    if (!quizId || !questionId || !selectedAnswerId.value) return
    if (isAnswerSubmitted.value) return
    if (!quizSession.value?.id) return

    const body: CheckAnswerRequest = {
      questionId: currentQuestion.value.id,
      answerId: selectedAnswerId.value
    }

    const response = await customFetch<CheckAnswerResponse>(
      `quiz-sessions/${quizSession.value.id}/check-answer`,
      {
        method: 'POST',
        body
      }
    )

    correctAnswerId.value = response.correctAnswerId
    explanation.value = response.explanation
    if (selectedAnswerId.value === correctAnswerId.value) correctAnswersCount.value++
    isAnswerSubmitted.value = true
  }

  function goToNextQuestion() {
    if (!isAnswerSubmitted.value) return
    if (isLastQuestion.value) return

    currentQuestionIndex.value++
    resetQuestionState()
  }

  function setSession(sessionId: string, createdAt: string) {
    if (!quiz.value) return
    quizSession.value = {
      id: sessionId,
      quizId: quiz.value.id,
      quizTitle: quiz.value.title,
      createdAt
    }
  }

  async function startSession(quizId: string) {
    const response = await customFetch<StartSessionResponse>('/quiz-sessions/start', {
      method: 'POST',
      body: { quizId }
    })

    setSession(response.sessionId, response.createdAt)
  }

  async function initializeSession(quizId: string) {
    await loadByQuizId(quizId)
    await startSession(quizId)
  }

  async function loadSummary(sessionId: string) {
    isLoading.value = true
    try {
      summary.value = await customFetch<QuizSessionSummary>(
        `/quiz-sessions/${sessionId}/summary`
      )
    } finally {
      isLoading.value = false
    }
  }

  return {
    // State
    quiz,
    quizSession,
    currentQuestionIndex,
    selectedAnswerId,
    isAnswerSubmitted,
    correctAnswerId,
    explanation,
    correctAnswersCount,
    isLoading,
    summary,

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
    isAnswerHighlighted,
    getHighlightColor,
    isAnswerMuted,

    // Actions
    setSession,
    startSession,
    loadByQuizId,
    initializeSession,
    selectAnswer,
    submitAnswer,
    goToNextQuestion,
    resetQuizState,
    resetQuestionState,
    loadSummary
  }
})
