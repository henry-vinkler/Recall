export type GroupQuiz = {
  id: string | number
  title: string
}

export type GroupMember = {
  id: string | number
  name: string
}

export type Group = {
  id: string | number
  name: string
  members: GroupMember[]
  quizzes: GroupQuiz[]
  category: string
}
