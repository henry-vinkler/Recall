import { defineStore } from 'pinia'
import { useApi } from '~/composables/useApi'
import type {
  QuestionnaireDto,
  QuestionDto,
  CheckAnswerRequest,
  CheckAnswerResponse
} from '~/types/StudentQuiz'

export const useStudentQuizStore = defineStore('studentQuiz', () => {
  const { customFetch } = useApi()

  const questionnaireTitle = ref('Küsimustik')
  const questions = ref<QuestionDto[]>([])
  const index = ref(0)

  const selectedId = ref<number | null>(null)
  const submitted = ref(false)
  const wasCorrect = ref<boolean | null>(null)
  const score = ref(0)

  const loading = ref(false)
  const error = ref<string | null>(null)

  const current = computed<QuestionDto | null>(() => questions.value[index.value] ?? null)
  const progressLabel = computed(
    () => `${Math.min(index.value + 1, questions.value.length)}/${questions.value.length}`
  )
  const canSubmit = computed(() => selectedId.value !== null && !submitted.value)
  const canGoNext = computed(() => submitted.value)

  type PageColor = 'primary' | 'secondary' | 'success' | 'info' | 'warning' | 'error' | 'neutral' | undefined
  function highlightColor(id: number): PageColor {
    if (!submitted.value) return selectedId.value === id ? 'primary' : undefined
    if (selectedId.value === id && wasCorrect.value === true) return 'success'
    if (selectedId.value === id && wasCorrect.value === false) return 'error'
    return undefined
  }

  const primaryLabel = computed(() =>
    !submitted.value
      ? 'Kontrolli vastust'
      : index.value < questions.value.length - 1
        ? 'Järgmine küsimus'
        : 'Lõpeta'
  )

  async function loadQuestionnaire(id: number) {
    loading.value = true
    error.value = null
    try {
      const data = await customFetch<QuestionnaireDto>(`/Question/questionnaire/${id}`)
      questionnaireTitle.value = data.title || 'Küsimustik'
      questions.value = data.questions ?? []
      index.value = 0
      selectedId.value = null
      submitted.value = false
      wasCorrect.value = null
      score.value = 0
    } catch (e: any) {
      error.value = e?.message ?? 'Viga küsimuste laadimisel'
    } finally {
      loading.value = false
    }
  }

  function selectAnswer(id: number) {
    if (submitted.value) return
    selectedId.value = id
  }

  async function submitOrNext() {
    const q = current.value
    if (!q) return

    if (!submitted.value) {
      if (selectedId.value === null) return
      try {
        const body: CheckAnswerRequest = { questionId: q.id, answerId: selectedId.value }
        const res = await customFetch<CheckAnswerResponse>('/Question/check', { method: 'POST', body })
        wasCorrect.value = res.correct
        if (res.correct) score.value++
        submitted.value = true
      } catch (e: any) {
        error.value = e?.message ?? 'Serveri viga vastuse kontrollimisel'
      }
    } else {
      if (index.value < questions.value.length - 1) {
        index.value++
        selectedId.value = null
        submitted.value = false
        wasCorrect.value = null
      } else {
        // summary
      }
    }
  }

  return {
    questionnaireTitle, questions, index,
    selectedId, submitted, wasCorrect, score,
    loading, error,
    current, progressLabel, canSubmit, canGoNext, highlightColor, primaryLabel,
    loadQuestionnaire, selectAnswer, submitOrNext
  }
})
