export type QuizSession = {
  id: string
  title: string
  questions: Question[]
  sessionStartedAt?: string
}
