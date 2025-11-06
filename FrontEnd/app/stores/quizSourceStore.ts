import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'

export const useQuizSourceStore = defineStore('quizSource', () => {
  const api = useApi()
  const quizSources = ref<QuizSource[]>([])
  const isLoading = ref(false)
  const isLoaded = ref(false)
  const categories = ref<string[]>([])

  const loadCategories = async () => {
    const data = await api.customFetch<string[]>('quizsource/categories')

    categories.value = data ?? []
  }

  const getQuizSourceBySlug = (slug: string) =>
    quizSources.value.find((source: QuizSource) => source.slug === slug)

  const loadQuizSources = async () => {
    if (isLoading.value) return
    isLoading.value = true

    try {
      const data = await api.customFetch<QuizSource[]>('quizsource')
      quizSources.value = data
    } finally {
      isLoading.value = false
    }
  }

  const getAll = async (force = false) => {
    if (isLoaded.value && !force) return
    const data = await api.customFetch<QuizSource[]>('quizsource')
    quizSources.value = data ?? []
    isLoaded.value = true
  }

  const addQuizSource = async (source: NewQuizSource) => {
    const savedQuizSource = await api.customFetch<QuizSource>('quizsource', {
      method: 'POST',
      body: source
    })

    quizSources.value = [...quizSources.value, savedQuizSource]
    categories.value = [...new Set([...categories.value, savedQuizSource.category])]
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
    isLoading,
    getAll,
    categories,
    loadCategories,
    loadQuizSources,
    getQuizSourceBySlug,
    addQuizSource,
    updateQuizSource,
    deleteQuizSource
  }
})
