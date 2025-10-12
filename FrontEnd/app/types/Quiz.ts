import type { Question } from './Question'

export type Quiz = {
    id: number
    title: string
    slug: string
    questions: Question[]
    createdAt: string
    updatedAt?: string | null
}