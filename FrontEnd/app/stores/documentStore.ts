import { defineStore } from 'pinia'
import type { LearningMaterial, NewLearningMaterial } from '~/types/learningMaterial'

export const useDocumentStore = defineStore('learningMaterial', () => {
  const documents = ref<LearningMaterial[]>([
  ])

  const addDocument = (document: NewLearningMaterial) => {
    const newDocument: LearningMaterial = {
      ...document,
      id: documents.value.length + 1,
      createdAt: new Date(),
      updatedAt: undefined
    }
    documents.value.push(newDocument)
  }

  const deleteDocument = (id?: number) => {
    documents.value = documents.value.filter((doc: LearningMaterial) => doc.id !== id)
  }

  return { documents, addDocument, deleteDocument }
})
