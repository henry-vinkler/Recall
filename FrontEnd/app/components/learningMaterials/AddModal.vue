<script setup lang="ts">
import type { FormError, FormErrorEvent } from '@nuxt/ui'
import type { NewLearningMaterial } from '~/types/learningMaterial'

const isAddModalopen = ref(false)
const { addDocument } = useDocumentStore()
const formState: NewLearningMaterial = reactive({
  title: '',
  content: ''
})

const validateForm = (state: NewLearningMaterial): FormError[] => {
  const errors: FormError[] = []
  Object.entries(state).forEach(([key, value]) => {
    if (!value) errors.push({ name: key, message: 'Required' })
  })
  return errors
}

async function onSubmit() {
  addDocument({ ...formState } as NewLearningMaterial)
  isAddModalopen.value = false
  await navigateTo('/manageLearningMaterials')
}

async function onError(event: FormErrorEvent) {
  if (event?.errors?.[0]?.id) {
    const element = document.getElementById(event.errors[0].id)
    element?.focus()
    element?.scrollIntoView({ behavior: 'smooth', block: 'center' })
  }
}
</script>

<template>
  <UModal v-model:open="isAddModalopen" title="New document" description="Add a new document to the database">
    <UButton label="New document" icon="i-lucide-plus" />
    <template #body>
      <UForm
        :validate="validateForm"
        :state="formState"
        class="space-y-4 w-full"
        @submit="onSubmit"
        @error="onError"
      >
        <UFormField label="Pealkiri" name="title">
          <UInput v-model="formState.title" class="w-full" />
        </UFormField>
        <UFormField label="Sisu" name="content">
          <UTextarea v-model="formState.content" autoresize class="w-full" />
        </UFormField>
        <UButton type="submit">
          Lisa
        </UButton>
      </UForm>
    </template>
  </UModal>
</template>
