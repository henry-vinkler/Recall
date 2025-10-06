import { defineStore } from 'pinia'
import type { Document, NewDocument } from '~/types/QuizSourceDocument'

export const useDocumentStore = defineStore('learningMaterial', () => {
  const documents = ref<Document[]>([])
  const categories = computed(() => documents.value.map((doc: Document) => doc.category))
  const document = computed(() =>
    documents.value.find((doc: Document) => doc.id === Number(useRoute().params.id))
  )

  const addDocument = (doc: NewDocument) => {
    const newDocument: Document = {
      ...doc,
      id: documents.value.length + 1,
      createdAt: new Date(),
      updatedAt: undefined
    }
    documents.value.push(newDocument)
  }

  const updateDocument = (id: number, updatedDoc: Document) => {
    const index = documents.value.findIndex((doc: Document) => doc.id === id)
    if (index !== -1) {
      documents.value[index] = {
        ...documents.value[index],
        ...updatedDoc,
        updatedAt: new Date()
      }
    }
  }

  const deleteDocument = (id?: number) => {
    documents.value = documents.value.filter((doc: Document) => doc.id !== id)
  }

  return {
    documents,
    categories,
    document,
    addDocument,
    updateDocument,
    deleteDocument
  }
})
