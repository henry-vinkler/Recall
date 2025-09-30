export type LearningMaterial = {
  id: number
  title: string
  content: string
  createdAt: Date
  updatedAt?: Date
}

export type NewLearningMaterial = Omit<LearningMaterial, 'id' | 'createdAt' | 'updatedAt'>

export type UpdateLearningMaterial = Partial<NewLearningMaterial> & { id: number }
