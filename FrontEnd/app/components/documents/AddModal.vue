<script setup lang="ts">
import type { FormErrorEvent } from '@nuxt/ui'
import { useElementSize } from '@vueuse/core'

const isModalopen = ref(false)

// Single composable that handles everything except textarea sizing
const {
  formState,
  availableCategories,
  addCategory,
  validateForm,
  handleFormError,
  submitDocument
} = useDocumentModal()

// Handle textarea sizing locally
const parentElement = ref<HTMLElement>()
const { height: parentHeight } = useElementSize(parentElement)
const textareaRows = ref(10)

const calculateTextareaRows = () => {
  if (!parentElement.value || !parentHeight.value) return
  const lineHeight = 22
  const calculatedRows = Math.floor(parentHeight.value / lineHeight)

  textareaRows.value = Math.max(8, Math.min(calculatedRows, 30))
}

watch(parentHeight, () => {
  calculateTextareaRows()
})

onMounted(() => {
  calculateTextareaRows()
})

async function onSubmit() {
  await submitDocument(() => {
    isModalopen.value = false
  })
}

async function onError(event: FormErrorEvent) {
  await handleFormError(event)
}
</script>

<template>
  <UModal
    v-model:open="isModalopen"
    :title="formState.title || 'New Document'"
    description="Add a new document to the database"
    :ui="{ body: 'mx-4 lg:mx-24 mb-9' }"
    fullscreen
  >
    <div>
      <UButton size="md" label="New document" icon="i-lucide-plus" />
    </div>
    <template #body>
      <UForm
        :validate="validateForm"
        :state="formState"
        class="space-y-4 mx-auto max-w-5xl h-full flex flex-1 flex-col"
        @submit="onSubmit"
        @error="onError"
      >
        <div class="flex gap-8 w-full">
          <UFormField label="Pealkiri" name="title" class="w-full">
            <UInput v-model="formState.title" placeholder="Add title" class="w-full" />
          </UFormField>
          <UFormField label="Valdkond" name="category" class="w-full">
            <USelectMenu
              v-model="formState.category"
              placeholder="Choose category or Create new"
              create-item
              :items="availableCategories"
              class="w-full"
              @create="addCategory"
            />
          </UFormField>
        </div>
        <UFormField ref="parentElement" label="Kirjeldus" name="description">
          <UTextarea
            v-model="formState.description"
            placeholder="Add comprehensive text for generating quoestions"
            :rows="4"
            min-rows="4"
            class="w-full"
          />
        </UFormField>
        <UFormField
          ref="parentElement"
          label="Sisu"
          name="content"
          class="flex-1"
        >
          <UTextarea
            v-model="formState.content"
            placeholder="Add comprehensive text for generating quoestions"
            :rows="textareaRows"
            min-rows="8"
            class="w-full h-full"
          />
        </UFormField>
        <UButton type="submit" class="w-fit justify-center">
          <RecallLogo color="default" size="size-6" />
          <span> Genereeri küsimused </span>
        </UButton>
      </UForm>
    </template>
  </UModal>
</template>
