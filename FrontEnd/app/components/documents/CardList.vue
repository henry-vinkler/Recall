<script setup lang="ts">
import type { Document } from '#imports'
import { storeToRefs } from 'pinia'

defineProps<{ title: string }>()

const { deleteDocument } = useDocumentStore()
const { documents } = storeToRefs(useDocumentStore())
const isDeleteModalOpen = ref(false)
const isShareModalOpen = ref(false)
const focusedCardId = ref()
const selectedDocument = ref<Document>()

const handleCardClick = (document: Document) => {
  focusedCardId.value = document.id
}

const handleDeleteClick = (document: Document) => {
  selectedDocument.value = document
  isDeleteModalOpen.value = true
}

const handleShareClick = (document: Document) => {
  selectedDocument.value = document
  isShareModalOpen.value = true
}
</script>

<template>
  <div class="flex flex-col h-full">
    <UCard
      v-if="documents.length === 0"
      variant="soft"
      class="flex flex-col justify-center flex-1"
      :ui="{ body: 'flex flex-col items-center gap-4 justify-center h-full' }"
    >
      <template #default>
        <h2 class="font-medium">No documents available</h2>
        <DocumentsAddModal />
      </template>
    </UCard>

    <div v-else class="flex flex-col gap-4 h-full overflow-y-auto">
      <div v-for="document in documents" :key="document.id" class="w-full">
        <DocumentsCard
          :document="document"
          :is-focused="document.id === focusedCardId"
          @document-select="handleCardClick"
          @document-delete="handleDeleteClick"
          @document-share="handleShareClick"
        />
      </div>
    </div>
  </div>

  <UModal
    v-model:open="isDeleteModalOpen"
    title="Delete exercise"
    description="Are you sure you want to delete this exercise?"
  >
    <template #body>
      <div v-if="selectedDocument">
        {{ selectedDocument.content }}
        <div class="flex gap-4 mt-4">
          <UButton
            label="Kustuta"
            icon="i-lucide-trash-2"
            color="error"
            size="md"
            @click="
              () => {
                deleteDocument(selectedDocument!.id)
                isDeleteModalOpen = false
              }
            "
          />
          <UButton
            label="Tühista"
            variant="outline"
            color="neutral"
            @click="isDeleteModalOpen = false"
          />
        </div>
      </div>
    </template>
  </UModal>

  <UModal
    v-model:open="isShareModalOpen"
    title="Share Exercise"
    description="Exercise details"
  >
    <template #body>
      <div v-if="selectedDocument" class="p-4">
        {{ selectedDocument.content }}
      </div>
    </template>
  </UModal>
</template>
