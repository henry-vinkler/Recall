import type { FormError, FormErrorEvent } from '@nuxt/ui'
import type { NewDocument } from '~/types/QuizSourceDocument'

export function useDocumentModal() {
  const { categories } = storeToRefs(useDocumentStore())
  const { addDocument } = useDocumentStore()

  const formState: NewDocument = reactive({
    title: '',
    category: '',
    content: '',
    description: ''
  })

  const availableCategories = ref([...categories.value])

  watch(
    categories,
    (newCategories) => {
      const uniqueCategories = [
        ...new Set([...availableCategories.value, ...newCategories])
      ]
      availableCategories.value = uniqueCategories
    },
    { immediate: true }
  )

  const validateForm = (state: NewDocument): FormError[] => {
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
    formState.title = ''
    formState.category = ''
    formState.content = ''
    formState.description = ''
  }

  const submitDocument = async (onClose?: () => void) => {
    addDocument({ ...formState } as NewDocument)
    resetForm()
    if (onClose) onClose()
    await navigateTo('/')
  }

  return {
    formState,
    availableCategories,
    addCategory,
    validateForm,
    handleFormError,
    resetForm,
    submitDocument
  }
}
