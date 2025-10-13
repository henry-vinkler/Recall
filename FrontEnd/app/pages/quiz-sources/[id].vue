<script setup lang="ts">
import { useDateFormat } from '@vueuse/core'
import { useQuizSourceForm } from '~/composables/useQuizSourceForm'
import { useQuizStore } from '~/stores/quizStore'

const route = useRoute()
const quizStore = useQuizStore()
const { getQuizSourceBySlug } = useQuizSourceStore()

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

const { currentQuiz, isGenerating, isSaving, isSaved } = storeToRefs(quizStore)

const formRef = ref()
const isFormEditingDisabled = ref<boolean>(true)

onMounted(async () => {
  if (quizSource.value?.id) {
    await quizStore.loadQuizBySource(quizSource.value.id)
  }
})

onUnmounted(() => {
  quizStore.clearCurrentQuiz()
})

function handleFormEditing() {
  isFormEditingDisabled.value = !isFormEditingDisabled.value
  resetForm()
}

async function handleFormSubmit() {
  const formErrors = validateForm(formState)
  if (formErrors.length > 0) return
  await submitQuizSourceForm()
  isFormEditingDisabled.value = true
}

const createdAt = useDateFormat(
  new Date(quizSource.value?.createdAt || ''),
  'DD.MM.YYYY HH:mm'
)

const handleGenerateQuiz = async () => {
  if (!quizSource.value?.id) return
  await quizStore.generateQuiz(quizSource.value.id)
}

const handleSaveQuiz = async () => {
  await quizStore.saveQuiz()
}
</script>

<template>
  <UDashboardPanel id="Õppematerjalid" :ui="{ body: 'sm:pt-0' }">
    <template #header>
      <UDashboardNavbar title="Õppematerjalid" :ui="{ right: 'gap-3' }">
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <QuizSourceAddModal />
          <!-- <DashboardHeaderButtonGroup /> -->
        </template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div class="grid grid-cols-2 gap-4 h-full">
        <div class="p-2 pt-0 flex flex-col h-full mb-16 overflow-y-auto">
          <div
            class="sticky top-0 flex justify-between items-center py-3 bg-default z-10"
          >
            <UButton
              label="Tagasi"
              icon="i-lucide-arrow-left"
              variant="ghost"
              color="neutral"
              size="sm"
              class="rounded-full"
              to="/"
            />
            <div class="flex self-end gap-2">
              <QuizSourceDeleteModal :quiz-source="quizSource!">
                <UButton
                  label="Kustuta"
                  icon="i-lucide-trash-2"
                  variant="ghost"
                  color="neutral"
                  size="sm"
                  class="rounded-full"
                />
              </QuizSourceDeleteModal>

              <UButton
                :label="isFormEditingDisabled ? 'Muuda' : 'Tühista'"
                :icon="isFormEditingDisabled ? 'i-lucide-edit-2' : 'i-lucide-x'"
                :variant="isFormEditingDisabled ? 'ghost' : 'outline'"
                :color="isFormEditingDisabled ? 'neutral' : 'neutral'"
                size="sm"
                class="rounded-full"
                @click="handleFormEditing"
              />

              <UButton
                label="Salvesta"
                :disabled="isFormEditingDisabled"
                :variant="isFormEditingDisabled ? 'subtle' : 'solid'"
                size="sm"
                icon="i-lucide-save"
                :color="isFormEditingDisabled ? 'neutral' : 'primary'"
                class="w-fit justify-center rounded-full"
                @click="handleFormSubmit"
              />
            </div>
          </div>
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
            @submit="handleFormSubmit"
          >
            <UFormField label="Pealkiri" name="title" :ui="{ label: 'text-muted' }">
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
            <UFormField label="Sisu" name="content" :ui="{ label: 'text-muted' }">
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
        </div>

        <div class="pt-3 overflow-hidden flex flex-col">
          <!-- No Quiz -->
          <div v-if="!currentQuiz && !isGenerating" class="h-full">
            <UCard
              variant="soft"
              class="flex flex-col justify-center h-full"
              :ui="{ body: 'flex flex-col items-center gap-4 justify-center h-full' }"
            >
              <UIcon name="i-lucide-brain-circuit" class="text-4xl text-gray-400" />
              <h3 class="text-lg font-medium text-gray-700">Küsimused puuduvad</h3>
              <p class="text-sm text-gray-500 text-center max-w-sm">
                Kliki nupule, et genereerida küsimused selle õppematerjali põhjal.
              </p>
              <UButton
                size="lg"
                class="mt-2"
                icon="i-lucide-sparkles"
                @click="handleGenerateQuiz"
              >
                Genereeri küsimused
              </UButton>
            </UCard>
          </div>

          <!-- Generating Quiz-->
          <div v-else-if="isGenerating" class="h-full">
            <UCard
              variant="soft"
              class="flex flex-col justify-center h-full"
              :ui="{ body: 'flex flex-col items-center gap-4 justify-center h-full' }"
            >
              <UIcon name="i-lucide-loader-2" class="text-4xl text-primary animate-spin" />
              <h3 class="text-lg font-medium">Küsimuste genereerimine...</h3>
              <p class="text-sm text-gray-500 text-center max-w-sm">
                Palun oota, AI analüüsib materjali ja koostab küsimusi.
              </p>
            </UCard>
          </div>

          <div v-else-if="currentQuiz" class="h-full flex flex-col">
            <div class="flex justify-between items-center p-4 border-b border-gray-200 dark:border-gray-700">
              <UButton
                icon="i-lucide-refresh-cw"
                size="sm"
                color="neutral"
                variant="ghost"
                :loading="isGenerating"
                @click="handleGenerateQuiz"
              >
                Genereeri uuesti
              </UButton>
              <UButton
                :icon="isSaved ? 'i-lucide-check' : 'i-lucide-save'"
                size="sm"
                :color="isSaved ? 'success' : 'primary'"
                :loading="isSaving"
                :disabled="isSaved"
                @click="handleSaveQuiz"
              >
                {{ isSaved ? 'Salvestatud' : 'Salvesta küsimused' }}
              </UButton>
            </div>
            <QuizView
              :quiz="currentQuiz"
            />
          </div>
        </div>
      </div>
    </template>
  </UDashboardPanel>
</template>