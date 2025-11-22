<script setup lang="ts">
import type { TabsItem } from '@nuxt/ui'
import { useQuizSourceForm } from '~/composables/useQuizSourceForm'
import { useQuizStore } from '~/stores/quizStore'

const route = useRoute()
const router = useRouter()
const quizStore = useQuizStore()
const { setCurrentQuiz, clearCurrentQuiz } = quizStore
const { getQuizSourceBySlug } = useQuizSourceStore()
const { isMobile } = useResponsive()

const quizSource = computed(() => getQuizSourceBySlug(route.params.id as string))

const {
  formState,
  availableCategories,
  addCategory,
  validateForm,
  handleFormError,
  resetForm,
  submitQuizSourceForm
} = useQuizSourceForm(quizSource)

const { quizzesBySource, currentQuiz, isGenerating, isSaving, hasUnsavedChanges } =
  storeToRefs(quizStore)

const formRef = ref()
const isFormEditingDisabled = ref<boolean>(true)
const showUnsavedChangesModal = ref(false)
const pendingAction = ref<(() => void) | null>(null)

onMounted(async () => {
  if (quizSource.value?.id) {
    await quizStore.getAllQuizzesBySource(quizSource.value.id)
    if (quizzesBySource.value.length > 0 && !currentQuiz.value) {
      setCurrentQuiz(quizzesBySource.value[0]!.id)
    }
  }
})

onUnmounted(() => {
  quizStore.clearCurrentQuiz()
})

const tabItems = computed(
  () =>
    [
      {
        label: 'Allikas',
        icon: 'i-lucide-book-open',
        slot: 'quiz-source' as const
      },
      {
        label: `Küsimustikud (${quizzesBySource.value.length})`,
        icon: 'i-lucide-check-square',
        slot: 'related-quizzes' as const
      }
    ] satisfies TabsItem[]
)

function handleSourceFormEditing() {
  isFormEditingDisabled.value = !isFormEditingDisabled.value
  resetForm()
}

async function handleSourceFormSubmit() {
  const formErrors = validateForm(formState)
  if (formErrors.length > 0) return

  await submitQuizSourceForm()
  isFormEditingDisabled.value = true
}

const createdAt = useDate(quizSource.value?.createdAt)

const handleGenerateQuiz = async () => {
  const executeGeneration = async () => {
    if (!quizSource.value?.id) return
    await quizStore.generateQuiz(quizSource.value.id)
  }

  if (hasUnsavedChanges.value) {
    pendingAction.value = executeGeneration
    showUnsavedChangesModal.value = true
  } else {
    await executeGeneration()
  }
}

const handleGenerateNewQuiz = async () => {
  const executeGeneration = async () => {
    clearCurrentQuiz()
    await handleGenerateQuiz()
  }

  if (hasUnsavedChanges.value) {
    pendingAction.value = executeGeneration
    showUnsavedChangesModal.value = true
  } else {
    await executeGeneration()
  }
}

const handleSaveQuiz = async () => {
  await quizStore.saveQuiz()
  quizStore.resetUnsavedChanges()
}

const handleSetCurrentQuiz = (quizId: string) => {
  if (hasUnsavedChanges.value) {
    pendingAction.value = () => {
      setCurrentQuiz(quizId)
    }
    showUnsavedChangesModal.value = true
  } else {
    setCurrentQuiz(quizId)
  }
}

const getButtonLabel = (label: string) => {
  return isMobile.value ? undefined : label
}

const handleModalSave = async () => {
  await handleSaveQuiz()
  if (pendingAction.value) {
    pendingAction.value()
    pendingAction.value = null
  }
  showUnsavedChangesModal.value = false
}

const handleModalDiscard = () => {
  // Restore current quiz from snapshot before executing pending action
  quizStore.restoreFromSnapshot()

  if (pendingAction.value) {
    pendingAction.value()
    pendingAction.value = null
  }
  showUnsavedChangesModal.value = false
}

const handleModalCancel = () => {
  pendingAction.value = null
  showUnsavedChangesModal.value = false
}

// Navigation guard for leaving the page
onBeforeRouteLeave((to, from, next) => {
  if (hasUnsavedChanges.value) {
    pendingAction.value = () => {
      router.push(to)
    }
    showUnsavedChangesModal.value = true
    next(false)
  } else {
    next()
  }
})
</script>

<template>
  <UDashboardPanel
    id="Õppematerjalid"
    :ui="{ body: 'sm:py-0 py-0' }"
  >
    <template #header>
      <UDashboardNavbar
        title="Õppematerjalid"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <QuizSourceAddModal />
          <!-- <DashboardHeaderButtonGroup /> -->
        </template>
      </UDashboardNavbar>

      <UDashboardToolbar
        :ui="{
          left: 'flex w-1/2 justify-between items-center',
          right: 'flex w-1/2 flex-row-reverse items-center'
        }"
      >
        <template #left>
          <UButton
            :label="getButtonLabel('Tagasi')"
            icon="i-lucide-arrow-left"
            variant="ghost"
            color="neutral"
            :size="isMobile ? 'md' : 'sm'"
            class="rounded-full"
            to="/"
          />
          <QuizSourceEditToolbar
            :quiz-source="quizSource"
            :is-editing-disabled="isFormEditingDisabled"
            @toggle-editing="handleSourceFormEditing"
            @submit="handleSourceFormSubmit"
          />
        </template>
        <template #right>
          <QuizActionsToolbar
            :is-saving="isSaving"
            :is-saved="!hasUnsavedChanges"
            :is-generating="isGenerating"
            @save="handleSaveQuiz"
            @generate="handleGenerateQuiz"
          />
        </template>
      </UDashboardToolbar>
    </template>

    <template #body>
      <TwoColumns
        :ui="{
          root: 'md:min-h-full ',
          left: 'pt-0 overflow-auto',
          right: 'px-2 overflow-auto'
        }"
      >
        <template #left>
          <UTabs
            :items="tabItems"
            variant="link"
            size="sm"
            :ui="{
              trigger: 'grow',
              label: 'pl-2 text-sm',
              content: ''
            }"
            class="gap-4 w-full"
          >
            <template #quiz-source>
              <div class="mb-2 text-sm text-muted">Autor</div>
              <UUser
                name="John Doe"
                :description="createdAt"
                size="xs"
                class="mb-6 ml-2"
              />

              <UForm
                ref="formRef"
                :state="formState"
                :validate="validateForm"
                :disabled="isFormEditingDisabled"
                class="space-y-5 mx-auto max-w-5xl w-full h-full flex flex-1 flex-col"
                @error="handleFormError"
                @submit="handleSourceFormSubmit"
              >
                <UFormField
                  label="Pealkiri"
                  name="title"
                  :ui="{ label: 'text-muted' }"
                >
                  <UTextarea
                    v-model="formState.title"
                    placeholder="Add Title"
                    :focus="!isFormEditingDisabled"
                    class="w-full"
                    :ui="{ base: 'text-xl font-bold' }"
                    variant="ghost"
                    autoresize
                    :rows="1"
                  />
                </UFormField>

                <UFormField
                  label="Valdkond"
                  name="category"
                  class="w-full"
                  :ui="{ label: 'text-muted' }"
                >
                  <USelectMenu
                    v-model="formState.category"
                    placeholder="Choose or create category"
                    create-item
                    variant="ghost"
                    :items="availableCategories"
                    class="w-full"
                    @create="addCategory"
                  />
                </UFormField>

                <UFormField
                  label="Kirjeldus"
                  name="description"
                  :ui="{ label: 'text-muted' }"
                >
                  <UTextarea
                    v-model="formState.description"
                    placeholder="Add short description of the document"
                    class="w-full"
                    variant="ghost"
                    autoresize
                    :rows="1"
                  />
                </UFormField>
                <UFormField
                  label="Sisu"
                  name="content"
                  :ui="{ label: 'text-muted' }"
                >
                  <UTextarea
                    v-model="formState.content"
                    placeholder="Add content of the document"
                    class="w-full"
                    variant="ghost"
                    autoresize
                    :rows="1"
                  />
                </UFormField>
              </UForm>
            </template>

            <template #related-quizzes>
              <UPageList
                :items="quizzesBySource"
                class="grid grid-cols-1 gap-2 md:gap-3 mt-1 mx-0.5"
              >
                <UPageCard
                  v-for="quiz in quizzesBySource"
                  :key="quiz.id"
                  variant="soft"
                  :highlight="quiz.id === currentQuiz?.id"
                  :ui="{
                    container: 'md:px-6 md:py-4',
                    body: '',
                    footer: 'flex space-x-2 pt-0 text-muted'
                  }"
                  @click="handleSetCurrentQuiz(quiz.id)"
                >
                  <template #body>
                    {{ quiz.title }}
                  </template>

                  <template #footer />
                </UPageCard>
              </UPageList>
              <UButton
                label="Uus küsimustik"
                variant="ghost"
                icon="i-heroicons-plus"
                class="mt-3 py-2"
                block
                @click="handleGenerateNewQuiz"
              />
            </template>
          </UTabs>
        </template>

        <template #right>
          <div
            v-if="!currentQuiz && !isGenerating"
            class="h-full py-4"
          >
            <QuizEmptyState @generate-quiz="handleGenerateQuiz" />
          </div>

          <div
            v-else-if="isGenerating"
            class="h-full"
          >
            <QuizGeneratingState />
          </div>

          <div
            v-else-if="currentQuiz"
            class="h-full flex flex-col"
          >
            <QuizEditingView />
          </div>
        </template>
      </TwoColumns>
    </template>
  </UDashboardPanel>

  <QuizUnsavedChangesModal
    v-model:open="showUnsavedChangesModal"
    :is-saving="isSaving"
    @save="handleModalSave"
    @discard="handleModalDiscard"
    @cancel="handleModalCancel"
  />
</template>
