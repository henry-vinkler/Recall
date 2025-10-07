export type QuizSource = {
  id: string
  title: string
  slug: string
  content: string
  description?: string
  category: string
  createdAt: Date
  updatedAt?: Date
}

export type NewQuizSource = Omit<QuizSource, 'id' | 'slug' | 'createdAt' | 'updatedAt'>
