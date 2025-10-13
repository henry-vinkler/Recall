import type { Question } from './Question'

export type Quiz = {
    id?: string
    title: string
    slug: string
    questions: Question[]
    quizSourceId: string
    createdAt?: string
    updatedAt?: string | null
}