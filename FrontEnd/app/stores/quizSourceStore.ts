import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'
import { useUserStore } from './userStore'

export const useQuizSourceStore = defineStore('quizSource', () => {
  const { currentUser } = useUserStore()
  const api = useApi()
  const quizSources = ref<QuizSource[]>([])
  const quizSource = ref<QuizSource>()
  const isLoading = ref(false)
  const categories = ref<string[]>([])

  const loadCategories = async () => {
    const data = await api.customFetch<string[]>('quizsource/categories')

    categories.value = data ?? []
  }

  const getQuizSourceBySlug = (slug: string) =>
    quizSources.value.find((source: QuizSource) => source.slug === slug)

  const getQuizSourceById = async (id: string) => {
    const source = await api.customFetch<QuizSource>(`quizsource/${id}`)
    quizSource.value = source
  }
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
    const updatedSource: Partial<QuizSource & { userId: string }> = {
      ...quizSources.value[index],
      ...updatedDoc,
      userId: currentUser?.id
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
    quizSource,
    isLoading,
    categories,
    loadCategories,
    loadQuizSources,
    getQuizSourceBySlug,
    getQuizSourceById,
    addQuizSource,
    updateQuizSource,
    deleteQuizSource
  }
})
