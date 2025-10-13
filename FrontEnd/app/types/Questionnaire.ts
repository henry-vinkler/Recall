export type Questionnaire = {
  id: number
  title: string
  description?: string
  createdAt?: string
}

export type NewQuestionnaire = Omit<Questionnaire, 'id' | 'createdAt'>
