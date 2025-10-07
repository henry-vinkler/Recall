import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'
import type { QuizSource, NewQuizSource } from '~/types/QuizSource'

export const useQuizSourceStore = defineStore('learningMaterial', () => {
  const api = useApi()

  onMounted(() => {
    loaddQuizSourcees()
  })

  const quizSources = ref<QuizSource[]>([])
  const categories = computed(() =>
    quizSources.value.map((source: QuizSource) => source.category)
  )

  const getQuizSourceBySlug = (slug: string) =>
    quizSources.value.find((source: QuizSource) => source.slug === slug)

  const loaddQuizSourcees = async () => {
    const config = useRuntimeConfig()
    const data = await api.customFetch<QuizSource[]>(
      config.public.backendApiUrl + 'quizsource'
    )
    quizSources.value = data
  }

  const addQuizSource = async (source: NewQuizSource) => {
    const newQuizSource: NewQuizSource = {
      ...source
    }

    const response = await api.customFetch<QuizSource>('quizsource', {
      method: 'POST',
      body: newQuizSource
    })
    quizSources.value.push(response)
  }

  const updateQuizSource = async (id: string, updatedDoc: Partial<QuizSource>) => {
    const index = quizSources.value.findIndex((source: QuizSource) => source.id === id)
    if (index === -1) {
      throw new Error(`QuizSource with id ${id} not found`)
      // TODO: Emit toast notification
    }

    const updatedSource: Partial<QuizSource> = {
      ...quizSources.value[index],
      ...updatedDoc
    }

    const response = await api.customFetch<QuizSource>(`quizsource/${id}`, {
      method: 'PUT',
      body: updatedSource
    })

    quizSources.value[index] = response

    return response
  }

  const deleteQuizSource = async (id: string) => {
    await api.customFetch(`quizsource/${id}`, {
      method: 'DELETE'
    })

    quizSources.value = quizSources.value.filter((source: QuizSource) => source.id !== id)
  }

  return {
    quizSources,
    getQuizSourceBySlug,
    categories,
    addQuizSource,
    updateQuizSource,
    deleteQuizSource
  }
})
