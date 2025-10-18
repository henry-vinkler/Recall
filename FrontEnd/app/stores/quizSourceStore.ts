import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'

export const useQuizSourceStore = defineStore('quizSource', () => {
  const api = useApi()
  const quizSources = ref<QuizSource[]>([])
  const isLoading = ref(false)
  const isLoaded = ref(false)
  const categories = computed(() =>
    quizSources.value.map((source: QuizSource) => source.category)
  )

  const getQuizSourceBySlug = (slug: string) =>
    quizSources.value.find((source: QuizSource) => source.slug === slug)

  const loadQuizSources = async (): Promise<void> => {
    if (isLoading.value) return
    isLoading.value = true

    try {
      const data = await api.customFetch<QuizSource[]>('quizsource')
      quizSources.value = data
    } catch (error) {
      console.log(error instanceof Error ? error.message : 'Error loading quiz sources')
      throw error
    } finally {
      isLoading.value = false
    }
  const getAll = async (force = false) => {
    if (isLoaded.value && !force) return
    const data = await api.customFetch<QuizSource[]>('quizsource')
    quizSources.value = data ?? []
    isLoaded.value = true
  }

  const loaddQuizSourcees = async () => {
    const config = useRuntimeConfig()
    const data = await api.customFetch<QuizSource[]>(
      config.public.backendApiUrl + 'quizsource'
    )
    quizSources.value = data
  }

  const addQuizSource = async (source: NewQuizSource) => {
    const savedQuizSource = await api.customFetch<QuizSource>('quizsource', {
      method: 'POST',
      body: source
    })

    quizSources.value.push(savedQuizSource)
    return savedQuizSource
  }

  const updateQuizSource = async (id: string, updatedDoc: Partial<QuizSource>) => {
    const index = quizSources.value.findIndex((source: QuizSource) => source.id === id)
    const updatedSource: Partial<QuizSource> = {
      ...quizSources.value[index],
      ...updatedDoc
    }

    const savedQuizSource = await api.customFetch<QuizSource>(`quizsource/${id}`, {
      method: 'PUT',
      body: updatedSource
    })

    quizSources.value[index] = savedQuizSource
    return savedQuizSource
  }

  const deleteQuizSource = async (id: string) => {
    await api.customFetch(`quizsource/${id}`, {
      method: 'DELETE'
    })

    quizSources.value = quizSources.value.filter((source: QuizSource) => source.id !== id)
  }

  return {
    quizSources,
    isLoaded,
    getQuizSourceBySlug,
    getAll,
    categories,
    loadQuizSources,
    getQuizSourceBySlug,
    addQuizSource,
    updateQuizSource,
    deleteQuizSource
  }
})
