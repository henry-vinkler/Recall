export const useQuizStore = defineStore('quiz', () => {
  const api = useApi()
  const currentQuiz = ref<Quiz | null>(null)
  const isGenerating = ref(false)
  const isSaving = ref(false)
  const isSaved = ref(false)
  const quizzes = ref<Quiz[]>([])
  const isLoading = ref(false)

  async function getAllQuizzes() {
    try {
      const data = await api.customFetch<Quiz[]>('/quiz')
      quizzes.value = data
    } catch (error) {
      console.error('Error loading quizzes:', error)
      quizzes.value = []
      throw error
    }
  }

  async function loadQuizBySource(quizSourceId: string) {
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
    } catch (error) {
      console.error(`Error retrieving quiz by ID:${quizId}`, error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  async function generateQuiz(quizSourceId: string, questionCount: number = 5) {
    isGenerating.value = true
    try {
      const data = await api.customFetch<Quiz>('/quiz/generate', {
        method: 'POST',
        body: { quizSourceId, questionCount }
      })
      currentQuiz.value = data
      isSaved.value = false
    } catch (error) {
      console.error(error instanceof Error ? error.message : 'Error generating quiz')
      throw error
    } finally {
      isGenerating.value = false
    }
  }

  async function saveQuiz() {
    if (!currentQuiz.value) return

    isSaving.value = true
    try {
      const savedQuiz = await api.customFetch<Quiz>('/quiz/save', {
        method: 'POST',
        body: currentQuiz.value
      })

      currentQuiz.value = JSON.parse(JSON.stringify(savedQuiz))
      isSaved.value = true
    } catch (error) {
      console.error(error instanceof Error ? error.message : 'Error saving quiz')
      throw error
    } finally {
      isSaving.value = false
    }
  }

  function clearCurrentQuiz() {
    currentQuiz.value = null
    isSaved.value = false
  }

  return {
    currentQuiz,
    isGenerating,
    isSaving,
    isSaved,
    quizzes,
    isLoading,
    getAllQuizzes,
    loadQuizBySource,
    getQuizById,
    generateQuiz,
    saveQuiz,
    clearCurrentQuiz
  }
})
