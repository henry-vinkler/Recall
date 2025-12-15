export type QuizSessionQuestionSummary = {
  questionId: string
  questionText: string
  isCorrect: boolean
  selectedAnswerText: string
  correctAnswerText: string
}

export type QuizSessionSummary = {
  sessionId: string
  quizId: string
  quizTitle: string
  totalQuestions: number
  correctAnswers: number
  incorrectAnswers: number
  correctPercentage: number
  startedAt: string
  endedAt?: string | null
  durationSeconds: number
  retryCount: number
  questions: QuizSessionQuestionSummary[]
}
