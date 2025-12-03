export type AnswerOptionDto = {
  id: string
  label: string
  text: string
}

export type QuestionDto = {
  id: string
  text: string
  options: AnswerOptionDto[]
  quizId: string
}

export type QuizDto = {
  id: string
  title: string
  category: string
  questions: QuestionDto[]
}

export type CheckAnswerRequest = {
  questionId: string
  answerId: string
}

export type CheckAnswerResponse = {
  correctAnswerId: string
  explanation: string
}
