import type { FormError, FormErrorEvent } from '@nuxt/ui'

export function useQuizSourceForm(
  existingQuizSource?: Ref<QuizSource | undefined> | QuizSource
) {
  const { categories } = storeToRefs(useQuizSourceStore())
  const { addQuizSource, updateQuizSource } = useQuizSourceStore()

  // Handle both ref and direct value
  const quizSourceRef = isRef(existingQuizSource)
    ? existingQuizSource
    : ref(existingQuizSource)

  const formState: NewQuizSource = reactive({
    title: quizSourceRef.value?.title || '',
    category: quizSourceRef.value?.category || '',
    content: quizSourceRef.value?.content || '',
    description: quizSourceRef.value?.description || ''
  })

  const availableCategories = ref([...categories.value])

  watch(
    categories,
    newCategories => {
      const uniqueCategories = [
        ...new Set([...availableCategories.value, ...newCategories])
      ]
      availableCategories.value = uniqueCategories
    },
    { immediate: true }
  )

  const validateForm = (state: NewQuizSource): FormError[] => {
    const errors: FormError[] = []
    Object.entries(state).forEach(([key, value]) => {
      if (!value) errors.push({ name: key, message: 'Required' })
    })
    return errors
  }

  const handleFormError = async (event: FormErrorEvent) => {
    if (event?.errors?.[0]?.id) {
      const element = document.getElementById(event.errors[0].id)
      element?.focus()
      element?.scrollIntoView({ behavior: 'smooth', block: 'center' })
    }
  }

  const addCategory = (category: string) => {
    if (!availableCategories.value.includes(category)) {
      availableCategories.value.push(category)
    }
    formState.category = category
    return category
  }

  const resetForm = () => {
    formState.title = quizSourceRef.value?.title || ''
    formState.category = quizSourceRef.value?.category || ''
    formState.content = quizSourceRef.value?.content || ''
    formState.description = quizSourceRef.value?.description || ''
  }

  const submitQuizSourceForm = async (onClose?: () => void) => {
    try {
      if (quizSourceRef.value) {
        await updateQuizSource(quizSourceRef.value.id, {
          ...formState
        } as Partial<QuizSource>)
        if (onClose) onClose()
      } else {
        const source = await addQuizSource({ ...formState } as NewQuizSource)
        resetForm()
        if (onClose) onClose()
        await navigateTo(`/quiz-sources/${source.slug}`)
      }
    } catch (error) {
      console.error('Error submitting quiz source:', error)
    }
  }

  return {
    formState,
    availableCategories,
    addCategory,
    validateForm,
    handleFormError,
    resetForm,
    submitQuizSourceForm
  }
}
