export type Questionnaire = {
  id: number
  title: string
  description?: string
  createdAt?: string
  updatedAt?: Date
}

export type NewQuestionnaire = Omit<Questionnaire, 'id' | 'createdAt' | 'updatedAt'>

