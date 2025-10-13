import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'
import type { Questionnaire, NewQuestionnaire } from '~/types/Questionnaire'

export const useQuestionnaireStore = defineStore('questionnaires', () => {
  const api = useApi()
  const items = ref<Questionnaire[]>([])
  const isLoaded = ref(false)

  const getById = (id: string | number) =>
    items.value.find(q => String(q.id) === String(id))

  const load = async () => {
    if (isLoaded.value) return
    try {
      const data = await api.customFetch<Questionnaire[]>('questionnaires')
      items.value = data ?? []
      isLoaded.value = true
    } catch (e) {
      console.error('Failed to load questionnaires:', e)
      items.value = []
      isLoaded.value = true
    }
  }

  const add = async (payload: NewQuestionnaire) => {
    const created = await api.customFetch<Questionnaire>('questionnaires', {
      method: 'POST',
      body: payload
    })
    items.value.push(created)
    return created
  }

  const update = async (id: number, patch: Partial<Questionnaire>) => {
    const updated = await api.customFetch<Questionnaire>(`questionnaires/${id}`, {
      method: 'PUT',
      body: patch
    })
    const i = items.value.findIndex(q => q.id === id)
    if (i !== -1) items.value[i] = updated
    return updated
  }

  const remove = async (id: number) => {
    await api.customFetch<void>(`questionnaires/${id}`, { method: 'DELETE' })
    items.value = items.value.filter(q => q.id !== id)
  }

  return { items, isLoaded, load, getById, add, update, remove }
})
