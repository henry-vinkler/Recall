export const useQuizStore = defineStore('quiz', () => {
  const api = useApi()
  const currentQuiz = ref<Quiz | null>(null)
  const isGenerating = ref(false)
  const isSaving = ref(false)
  const isSaved = ref(true)
  const quizzes = ref<Quiz[]>([])
  const quizzesBySource = ref<Quiz[]>([])
  const isLoading = ref(false)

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
      isSaved.value = true
    } catch (error) {
      console.error('No saved quiz found for this source.')
      currentQuiz.value = null
      isSaved.value = false
      throw error
    }
  }

  async function getQuizById(quizId: string) {
    try {
      isLoading.value = true
      const data = await api.customFetch<Quiz>(`/quiz/${quizId}`)
      currentQuiz.value = data || null
    } finally {
      isLoading.value = false
    }
  }

  async function generateQuiz(quizSourceId: string, questionCount: number = 5) {
    isGenerating.value = true
    try {
      const data = await api.customFetch<Quiz>('/quiz/generate', {
        method: 'POST',
        body: {
          quizSourceId,
          questionCount,
          quizId: currentQuiz.value?.id,
          title: currentQuiz.value?.title,
          slug: currentQuiz.value?.slug
        }
      })

      currentQuiz.value = data
      isSaved.value = false
    } finally {
      isGenerating.value = false
    }
  }

  async function saveQuiz() {
    if (!currentQuiz.value) return

    isSaving.value = true
    try {
      const savedQuiz = await api.customFetch<Quiz>('/quiz/update', {
        method: 'PUT',
        body: currentQuiz.value
      })

      currentQuiz.value = savedQuiz
      updateOrPushQuiz(quizzes.value, savedQuiz)
      updateOrPushQuiz(quizzesBySource.value, savedQuiz)

      isSaved.value = true
    } finally {
      isSaving.value = false
    }
  }

  function setCurrentQuiz(quizId: string) {
    currentQuiz.value = quizzesBySource.value.find(q => q.id === quizId) || null
  }

  function clearCurrentQuiz() {
    currentQuiz.value = null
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
    const index = array.findIndex(q => q.id === quiz.id)
    if (index === -1) {
      array.push(quiz)
    } else {
      array[index] = quiz
    }
  }

  return {
    currentQuiz,
    isGenerating,
    isSaving,
    isSaved,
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
    deleteQuiz
  }
})
