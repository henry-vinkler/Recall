<script setup lang="ts">
import { useDateFormat } from '@vueuse/core'

const { getQuizSourceBySlug } = useQuizSourceStore()
const route = useRoute()

const quizSource = computed(() => getQuizSourceBySlug(route.params.id as string))

// Use the enhanced useDocumentModal composable with existing quiz source data
const {
  formState,
  availableCategories,
  addCategory,
  validateForm,
  handleFormError,
  resetForm,
  submitQuizSourceForm
} = useDocumentModal(quizSource)

const isFormDisabled = ref<boolean>(true)

function handleCancelFormEditing() {
  isFormDisabled.value = !isFormDisabled.value
  resetForm()
}

async function handleFormSubmit() {
  await submitQuizSourceForm()
  isFormDisabled.value = true
}

const createdAtFormatted = useDateFormat(
  new Date(quizSource.value?.createdAt || ''),
  'DD.MM.YYYY HH:mm'
)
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
          <DashboardHeaderButtonGroup />
        </template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div class="grid grid-cols-2 gap-4 h-full">
        <div class="p-2 pt-0 flex flex-col h-full mb-16">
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
              <UButton
                label="Kustuta"
                icon="i-lucide-trash-2"
                variant="ghost"
                color="neutral"
                size="sm"
                class="rounded-full"
              />

              <UButton
                :label="isFormDisabled ? 'Muuda' : 'Tühista'"
                :icon="isFormDisabled ? 'i-lucide-edit-2' : 'i-lucide-x'"
                :variant="isFormDisabled ? 'ghost' : 'outline'"
                :color="isFormDisabled ? 'neutral' : 'neutral'"
                size="sm"
                class="rounded-full"
                @click="handleCancelFormEditing"
              />

              <UButton
                label="Salvesta"
                :disabled="isFormDisabled"
                :variant="isFormDisabled ? 'subtle' : 'solid'"
                size="sm"
                icon="i-lucide-save"
                type="submit"
                :color="isFormDisabled ? 'neutral' : 'primary'"
                class="w-fit justify-center rounded-full"
              />
            </div>
          </div>
          <div class="mb-2 text-sm text-muted">Autor</div>
          <UUser
            name="John Doe"
            :description="createdAtFormatted"
            size="xs"
            class="mb-6 ml-2"
          />

          <UForm
            :state="formState"
            :validate="validateForm"
            :disabled="isFormDisabled"
            class="space-y-5 mx-auto max-w-5xl w-full h-full flex flex-1 flex-col"
            @error="handleFormError"
            @submit="handleFormSubmit"
          >
            <UFormField label="Pealkiri" name="title" :ui="{ label: 'text-muted' }">
              <UTextarea
                v-model="formState.title"
                placeholder="Add Title"
                :focus="!isFormDisabled"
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
                :ui="{ base: '' }"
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
                :ui="{ base: '' }"
                variant="ghost"
                autoresize
                :rows="1"
              />
            </UFormField>
          </UForm>
        </div>

        <div class="p-2">
          <UCard
            variant="soft"
            class="flex flex-col justify-center flex-1 h-96"
            :ui="{ body: 'flex flex-col items-center gap-4 justify-center h-full' }"
          >
            <template #default>
              <h2 class="font-medium">No quizes available</h2>
              <UButton type="submit" class="w-fit justify-center">
                <RecallLogo color="default" size="size-6" />
                <span> Genereeri küsimused </span>
              </UButton>
            </template>
          </UCard>
        </div>
      </div>
    </template>
  </UDashboardPanel>
</template>
