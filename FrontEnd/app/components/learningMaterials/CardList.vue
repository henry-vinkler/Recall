<script setup lang="ts">
import { storeToRefs } from 'pinia'

defineProps<{ title: string }>()

const { deleteDocument } = useDocumentStore()
const { documents } = storeToRefs(useDocumentStore())
const isDeleteModalOpen = ref(false)
const isShareModalOpen = ref(false)
const focusedCardId = ref()
const selectedDocument = ref<LearningMaterial>()

const handleCardClick = (document: LearningMaterial) => {
  focusedCardId.value = document.id
}

const handleDeleteClick = (document: LearningMaterial) => {
  selectedDocument.value = document
  isDeleteModalOpen.value = true
}

const handleShareClick = (document: LearningMaterial) => {
  selectedDocument.value = document
  isShareModalOpen.value = true
}
</script>

<template>
  <UCard v-if="documents.length === 0" class="p-4" :ui="{ header: 'flex justify-between' }">
    <template #header>
      <h2 class="text-lg font-medium">
        No documents available
      </h2>
      <LearningMaterialsAddModal />
    </template>
  </UCard>

  <div v-for="document in documents" :key="document.id" class="w-full">
    <LearningMaterialsCard
      :document="document"
      :is-focused="document.id === focusedCardId"
      @document-select="handleCardClick"
      @document-delete="handleDeleteClick"
      @document-share="handleShareClick"
    />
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
                deleteDocument(selectedDocument!.id);
                isDeleteModalOpen = false;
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
