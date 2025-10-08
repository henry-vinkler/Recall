<script setup lang="ts">
import type { FormErrorEvent } from '@nuxt/ui'
import { useElementSize } from '@vueuse/core'
import { useQuizSourceForm } from '~/composables/useQuizSourceForm'

const isModalopen = ref(false)

const {
  formState,
  availableCategories,
  addCategory,
  validateForm,
  handleFormError,
  submitQuizSourceForm
} = useQuizSourceForm()

const parentElement = ref<HTMLElement>()
const { height: parentHeight } = useElementSize(parentElement)
const textareaRows = ref(10)

const calculateTextareaRows = () => {
  if (!parentElement.value || !parentHeight.value) return
  const heightBuffer = 32
  const lineHeight = 22
  const calculatedRows = Math.floor((parentHeight.value - heightBuffer) / lineHeight)

  textareaRows.value = Math.max(8, Math.min(calculatedRows, 30))
}

watch(parentHeight, () => {
  calculateTextareaRows()
})

onMounted(() => {
  calculateTextareaRows()
})

async function onSubmit() {
  await submitQuizSourceForm(() => {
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
    :title="formState.title || 'New Quiz Source'"
    description="Add a new quiz source to the database"
    :ui="{ body: 'mx-4 lg:mx-24 mb-9' }"
    fullscreen
  >
    <UButton size="md" label="New quiz source" icon="i-lucide-plus" />
    <template #body>
      <UForm
        :validate="validateForm"
        :state="formState"
        class="space-y-4 mx-auto md:max-w-2xl lg:max-w-4xl h-full flex flex-1 flex-col"
        @submit="onSubmit"
        @error="onError"
      >
        <div class="flex gap-8 w-full">
          <UFormField label="Pealkiri" name="title" class="w-full">
            <UInput
              v-model="formState.title"
              variant="soft"
              placeholder="Add title"
              class="w-full"
            />
          </UFormField>
          <UFormField label="Valdkond" name="category" class="w-full">
            <USelectMenu
              v-model="formState.category"
              variant="soft"
              placeholder="Choose or create category"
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
            variant="soft"
            placeholder="Add short description of the document"
            :rows="1"
            :maxrows="2"
            autoresize
            min-rows="4"
            class="w-full"
            :ui="{ base: 'resize-none' }"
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
            variant="soft"
            placeholder="Add comprehensive text for generating quoestions"
            :rows="textareaRows"
            min-rows="8"
            class="w-full h-full"
            :ui="{ base: 'resize-none' }"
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
