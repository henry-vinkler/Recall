import type { Quiz } from '~/types/Quiz'

export const useQuizStore = defineStore('quiz', () => {
    const api = useApi()
    const currentQuiz = ref<Quiz | null>(null)
    const isGenerating = ref(false)
    const isSaving = ref(false)

    async function loadQuizBySource(quizSourceId: string) {
    try {
      const data = await api.customFetch<Quiz>(`/quiz/by-source/${quizSourceId}`)
      currentQuiz.value = data
    }
    catch (error) {
      console.log('No saved quiz found for this source.')
      currentQuiz.value = null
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
    }
    finally {
      isGenerating.value = false
    }
  }

  async function saveQuiz() {
    if (!currentQuiz.value) {
      console.error('No quiz to save.')
      return
    }

    isSaving.value = true
    try {
      const savedQuiz = await api.customFetch<Quiz>('/quiz/save', {
        method: 'POST',
        body: currentQuiz.value
      })
      currentQuiz.value = savedQuiz
    } catch (error) {
      console.error('Failed to save quiz:', error)
    } finally {
      isSaving.value = false
    }
  }

  function clearCurrentQuiz() {
    currentQuiz.value = null
  }

  return {
    currentQuiz,
    isGenerating,
    isSaving,
    loadQuizBySource,
    generateQuiz,
    saveQuiz,
    clearCurrentQuiz
  }

})