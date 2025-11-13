export type Question = {
  id: string
  text: string
  orderNo: number
  answers: Answer[]
  quizId: string
  explanation?: string
}
