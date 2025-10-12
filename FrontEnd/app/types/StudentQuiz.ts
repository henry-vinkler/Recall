export type AnswerOptionDto = {
  id: number
  label: string
  text: string
}

export type QuestionDto = {
  id: number
  text: string
  options: AnswerOptionDto[]
}

export type QuestionnaireDto = {
  id: number
  title: string
  questions: QuestionDto[]
}

export type CheckAnswerRequest = { questionId: number; answerId: number }
export type CheckAnswerResponse = { correct: boolean }
