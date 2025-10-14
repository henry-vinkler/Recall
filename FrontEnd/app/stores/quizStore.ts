import type { Quiz } from '~/types/Quiz'

export const useQuizStore = defineStore('quiz', () => {
    const api = useApi()
    const currentQuiz = ref<Quiz | null>(null)
    const isGenerating = ref(false)
    const isSaving = ref(false)
    const isSaved = ref(false)

    async function loadQuizBySource(quizSourceId: string) {
    try {
      const data = await api.customFetch<Quiz>(`/quiz/by-source/${quizSourceId}`)
      currentQuiz.value = data
      isSaved.value = true
    }
    catch (error) {
      console.log('No saved quiz found for this source.')
      currentQuiz.value = null
      isSaved.value = false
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

      const toast = useToast()
      toast.add({
        title: 'Küsimused genereeritud',
        description: 'Küsimused on genereeritud! Kliki "Salvesta" nende salvestamiseks.',
        color: 'success',
        icon: 'i-lucide-check-circle'
      })
    }
    finally {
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
    loadQuizBySource,
    generateQuiz,
    saveQuiz,
    clearCurrentQuiz
  }

})