export type Quiz = {
  id: string
  title: string
  category: string
  slug: string
  questions: Question[]
  quizSourceId: string
  variant?: number
  createdAt?: string
  updatedAt?: string | null
}
