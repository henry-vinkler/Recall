export type QuizSession = {
  id: string
  quizId: string
  quizTitle: string
  userId?: string
  createdAt: string
  updatedAt?: string
  endedAt?: string | null
}
