export const useQuizStore = defineStore('quiz', () => {
  const api = useApi()
  const currentQuiz = ref<Quiz | null>(null)
  const isGenerating = ref(false)
  const isSaving = ref(false)
  const isSaved = ref(false)
  const items = ref<Quiz[]>([])
  const isLoaded = ref(false)

  async function getAll() {
    try {
      const data = await api.customFetch<Quiz[]>('/quiz')
      items.value = data
      isLoaded.value = true
    } catch (error) {
      items.value = []
      isLoaded.value = true
    }
  }

  async function loadQuizBySource(quizSourceId: string) {
    try {
      const data = await api.customFetch<Quiz>(`/quiz/by-source/${quizSourceId}`)
      currentQuiz.value = data
      isSaved.value = true
    } catch (error) {
      console.log('No saved quiz found for this source.')
      currentQuiz.value = null
      isSaved.value = false
      throw error
    }
  }

  async function generateQuiz(quizSourceId: string, questionCount: number = 5) {
    isGenerating.value = true
    try {
      const data = await api.customFetch<Quiz>('/quiz/generate55', {
        method: 'POST',
        body: { quizSourceId, questionCount }
      })
      currentQuiz.value = data
      isSaved.value = false
    } catch (error) {
      console.log(error instanceof Error ? error.message : 'Error generating quiz')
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

      currentQuiz.value = savedQuiz
      isSaved.value = true

      const toast = useToast()
      toast.add({
        title: 'Küsimused salvestatud',
        description: 'Küsimused on edukalt andmebaasi salvestatud!',
        color: 'success',
        icon: 'i-lucide-check-circle'
      })
    } catch (error: any) {
      const toast = useToast()
      toast.add({
        title: 'Salvestamine ebaõnnestus',
        description: 'Viga küsimuste salvestamisel andmebaasi!',
        color: 'error',
        icon: 'i-lucide-alert-circle'
      })
    } catch (error) {
      console.log(error instanceof Error ? error.message : 'Error saving quiz')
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
    items,
    isLoaded,
    getAll,
    loadQuizBySource,
    generateQuiz,
    saveQuiz,
    clearCurrentQuiz
  }
})
