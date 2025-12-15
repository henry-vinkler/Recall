export const useQuizStore = defineStore('quiz', () => {
  const api = useApi()
  const currentQuiz = ref<Quiz | null>(null)
  const quizSnapshot = ref<Quiz | null>(null)
  const isGenerating = ref(false)
  const isSaving = ref(false)
  const quizzes = ref<Quiz[]>([])
  const quizzesBySource = ref<Quiz[]>([])
  const isLoading = ref(false)
  const toast = useToast()

  const hasUnsavedChanges = computed(() => {
    if (!currentQuiz.value) return false
    if (!quizSnapshot.value) return true
    return JSON.stringify(currentQuiz.value) !== JSON.stringify(quizSnapshot.value)
  })

  async function getAllQuizzes() {
    const data = await api.customFetch<Quiz[]>('/quiz')
    quizzes.value = data
  }

  async function getAllQuizzesBySource(quizSourceId: string) {
    const data = await api.customFetch<Quiz[]>(`/quiz?quizSourceId=${quizSourceId}`)
    quizzesBySource.value = data
  }

  async function getQuizBySource(quizSourceId: string) {
    try {
      const data = await api.customFetch<Quiz>(`/quiz/by-source/${quizSourceId}`)
      currentQuiz.value = data
      quizSnapshot.value = JSON.parse(JSON.stringify(data))
    } catch (error) {
      console.error('No saved quiz found for this source.')
      currentQuiz.value = null
      quizSnapshot.value = null
      throw error
    }
  }

  async function getQuizById(quizId: string) {
    try {
      isLoading.value = true
      const data = await api.customFetch<Quiz>(`/quiz/${quizId}`)
      currentQuiz.value = data || null
      if (currentQuiz.value) {
        quizSnapshot.value = JSON.parse(JSON.stringify(currentQuiz.value))
      }
    } finally {
      isLoading.value = false
    }
  }

  async function generateQuiz(
    quizSourceId: string,
    settings?: {
      questionCount: number
      difficulty: number
      language: string
      creativity: number
    }
  ) {
    isGenerating.value = true
    try {
      const data = await api.customFetch<Quiz>('/quiz/generate', {
        method: 'POST',
        body: {
          quizSourceId,
          questionCount: settings?.questionCount,
          difficulty: settings?.difficulty,
          language: settings?.language,
          creativity: settings?.creativity,
          quizId: currentQuiz.value?.id,
          slug: currentQuiz.value?.slug,
          variant: currentQuiz.value?.variant
        }
      })

      currentQuiz.value = data
      quizSnapshot.value = null
    } finally {
      isGenerating.value = false
    }
  }

  async function saveQuiz() {
    if (!currentQuiz.value) return false
    const hasEmptyQuestion = currentQuiz.value.questions.some(
      q => !q.text || q.text.trim() === ''
    )

    if (hasEmptyQuestion) {
      toast.add({
        title: 'Küsimusel puudub tekst',
        description: 'Palun täida kõik küsimuse väljad enne salvestamist.',
        color: 'warning',
        icon: 'i-lucide-alert-circle'
      })
      return false
    }

    isSaving.value = true
    try {
      const savedQuiz = await api.customFetch<Quiz>('/quiz/save', {
        method: 'POST',
        body: currentQuiz.value
      })

      currentQuiz.value = { ...savedQuiz, id: savedQuiz.id }
      quizSnapshot.value = JSON.parse(JSON.stringify(currentQuiz.value))

      updateOrPushQuiz(quizzes.value, currentQuiz.value)
      updateOrPushQuiz(quizzesBySource.value, currentQuiz.value)

      toast.add({
        title: 'Küsimused salvestatud',
        description: 'Küsimused on edukalt andmebaasi salvestatud!',
        color: 'success',
        icon: 'i-lucide-check-circle'
      })

      return true
    } finally {
      isSaving.value = false
    }
  }

  function setCurrentQuiz(quizId: string) {
    currentQuiz.value = quizzesBySource.value.find(q => q.id === quizId) || null
    if (currentQuiz.value) {
      quizSnapshot.value = JSON.parse(JSON.stringify(currentQuiz.value))
    }
  }

  function clearCurrentQuiz() {
    currentQuiz.value = null
    quizSnapshot.value = null
  }

  function resetUnsavedChanges() {
    if (currentQuiz.value) {
      quizSnapshot.value = JSON.parse(JSON.stringify(currentQuiz.value))
    }
  }

  function restoreFromSnapshot() {
    if (quizSnapshot.value) {
      const restoredQuiz = JSON.parse(JSON.stringify(quizSnapshot.value))
      currentQuiz.value = restoredQuiz
      updateOrPushQuiz(quizzes.value, restoredQuiz)
      updateOrPushQuiz(quizzesBySource.value, restoredQuiz)
    } else {
      currentQuiz.value = null
    }
  }

  async function deleteQuiz(quizId: string) {
    await api.customFetch(`/quiz/${quizId}`, {
      method: 'DELETE'
    })

    quizzes.value = quizzes.value.filter(q => q.id !== quizId)
    quizzesBySource.value = quizzesBySource.value.filter(q => q.id !== quizId)

    if (currentQuiz.value?.id === quizId) {
      currentQuiz.value = null
    }
  }

  function updateOrPushQuiz(array: Quiz[], quiz: Quiz) {
    const index = array.findIndex(q => q.variant === quiz.variant)
    if (index !== -1) {
      array[index] = quiz
      return
    }
    array.push(quiz)
  }

  function reorderQuestions() {
    if (!currentQuiz.value) return
    currentQuiz.value.questions.forEach((q, index) => {
      q.orderNo = index + 1
    })
  }

  function addQuestion() {
    if (!currentQuiz.value) return null

    const questionId = crypto.randomUUID()
    const newQuestion: Question = {
      id: questionId,
      quizId: currentQuiz.value.id,
      text: '',
      explanation: '',
      orderNo: currentQuiz.value.questions.length + 1,
      answers: [
        { id: crypto.randomUUID(), text: '', isCorrect: true, questionId },
        { id: crypto.randomUUID(), text: '', isCorrect: false, questionId },
        { id: crypto.randomUUID(), text: '', isCorrect: false, questionId },
        { id: crypto.randomUUID(), text: '', isCorrect: false, questionId }
      ]
    }

    currentQuiz.value.questions.push(newQuestion)
    return questionId
  }

  function deleteQuestion(questionId: string) {
    if (!currentQuiz.value) return
    currentQuiz.value.questions = currentQuiz.value.questions.filter(
      q => q.id !== questionId
    )
    reorderQuestions()
  }

  return {
    currentQuiz,
    isGenerating,
    isSaving,
    hasUnsavedChanges,
    quizzes,
    quizzesBySource,
    isLoading,
    getAllQuizzes,
    getAllQuizzesBySource,
    getQuizBySource,
    getQuizById,
    generateQuiz,
    saveQuiz,
    setCurrentQuiz,
    clearCurrentQuiz,
    deleteQuiz,
    addQuestion,
    deleteQuestion,
    reorderQuestions,
    resetUnsavedChanges,
    restoreFromSnapshot
  }
})
