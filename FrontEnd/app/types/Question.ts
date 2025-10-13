import type { Answer } from './Answer'

export type Question = {
    id?: string
    text: string
    answers: Answer[]
    quizId?: string
}