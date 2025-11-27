<script setup lang="ts">
import type { FormErrorEvent } from '@nuxt/ui'
import { useElementSize } from '@vueuse/core'

const isOpen = defineModel<boolean>('open')

const {
  formState,
  availableCategories,
  addCategory,
  validateForm,
  handleFormError,
  submitQuizSourceForm,
  resetForm
} = useQuizSourceForm()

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
  await submitQuizSourceForm(() => {
    isOpen.value = false
  })
}

async function onError(event: FormErrorEvent) {
  await handleFormError(event)
}

async function handleClose() {
  resetForm()
  isOpen.value = false
}
</script>

<template>
  <UModal
    v-model:open="isOpen"
    :title="formState.title || 'Uus allikas'"
    description="Lisa uus allikas, et alustada küsimuste genereerimist."
    :ui="{ content: 'h-full xl:min-w-1/2 md:min-w-2/3' }"
  >
    <template #body>
      <UForm
        :validate="validateForm"
        :state="formState"
        class="flex flex-1 flex-col space-y-4 mx-auto h-full"
        @submit="onSubmit"
        @error="onError"
      >
        <div class="flex sm:gap-8 gap-4 w-full sm:flex-row flex-col">
          <UFormField
            label="Pealkiri"
            name="title"
            class="w-full"
          >
            <UInput
              v-model="formState.title"
              variant="soft"
              placeholder="Lisa pealkiri"
              class="w-full"
            />
          </UFormField>
          <UFormField
            label="Valdkond"
            name="category"
            class="w-full"
          >
            <USelectMenu
              v-model="formState.category"
              variant="soft"
              placeholder="Vali või loo uus valdkond"
              create-item
              :items="availableCategories"
              class="w-full"
              @create="addCategory"
            />
          </UFormField>
        </div>
        <UFormField
          ref="parentElement"
          label="Kirjeldus"
          name="description"
        >
          <UTextarea
            v-model="formState.description"
            variant="soft"
            placeholder="Lisa lühike allika kirjeldus"
            :rows="1"
            :maxrows="3"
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
          class="h-full mb-0"
        >
          <UTextarea
            v-model="formState.content"
            variant="soft"
            placeholder="Lisa allika tekst"
            :rows="textareaRows"
            min-rows="6"
            class="w-full h-full"
            :ui="{ base: 'resize-none' }"
          />
        </UFormField>
        <div class="flex gap-4 pt-3">
          <UButton
            type="submit"
            class="w-full justify-center"
          >
            <RecallLogo
              color="default"
              size="size-6"
            />
            <span> Loo küsimused </span>
          </UButton>
          <UButton
            label="Tühista"
            icon="i-lucide-x"
            variant="ghost"
            color="neutral"
            class="w-full justify-center"
            @click="handleClose"
          />
        </div>
      </UForm>
    </template>
  </UModal>
</template>
