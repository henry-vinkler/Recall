export type Document = {
  id: number
  title: string
  content: string
  description?: string
  category: string
  createdAt: Date
  updatedAt?: Date
}

export type NewDocument = Omit<Document, 'id' | 'createdAt' | 'updatedAt'>

export type UpdateLearningMaterial = Partial<NewDocument> & { id: number }
