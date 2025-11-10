export type QuizSession = {
  id: string
  title: string
  questions: Question[]
  sessionId?: string
  sessionStartedAt?: string
}
