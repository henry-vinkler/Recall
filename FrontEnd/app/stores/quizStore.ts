import type { Quiz } from '~/types/Quiz'

export const useQuizStore = defineStore('quiz', () => {
    //const api = useApi()

    const currentQuiz = ref<Quiz | null>(null)
    const isGenerating = ref(false)

    const dummyQuiz: Quiz = {
    id: 1,
    title: "JavaScript Basics Quiz",
    slug: "javascript-basics-quiz",
    createdAt: "2024-10-12T10:30:00Z",
    updatedAt: null,
    questions: [
      {
        id: 1,
        text: "What is the correct way to declare a variable in JavaScript?",
        quizId: 1,
        answers: [
          { id: 1, text: "var myVar = 5;", isCorrect: true, questionId: 1 },
          { id: 2, text: "variable myVar = 5;", isCorrect: false, questionId: 1 },
          { id: 3, text: "v myVar = 5;", isCorrect: false, questionId: 1 },
          { id: 4, text: "declare myVar = 5;", isCorrect: false, questionId: 1 }
        ]
      },
      {
        id: 2,
        text: "Which of the following is NOT a JavaScript data type?",
        quizId: 1,
        answers: [
          { id: 5, text: "String", isCorrect: false, questionId: 2 },
          { id: 6, text: "Boolean", isCorrect: false, questionId: 2 },
          { id: 7, text: "Float", isCorrect: true, questionId: 2 },
          { id: 8, text: "Number", isCorrect: false, questionId: 2 }
        ]
      },
      {
        id: 3,
        text: "What does '===' operator do in JavaScript?",
        quizId: 1,
        answers: [
          { id: 9, text: "Assigns a value", isCorrect: false, questionId: 3 },
          { id: 10, text: "Compares values only", isCorrect: false, questionId: 3 },
          { id: 11, text: "Compares values and types", isCorrect: true, questionId: 3 },
          { id: 12, text: "Creates a new variable", isCorrect: false, questionId: 3 }
        ]
      }
    ]
  }

  const generateQuiz = async (quizSourceTitle: string) => {
    isGenerating.value = true
    
    await new Promise(resolve => setTimeout(resolve, 2000))
    
    currentQuiz.value = { ...dummyQuiz, title: `${quizSourceTitle} - Küsimused` }

    isGenerating.value = false
    return currentQuiz.value
  }

  const clearCurrentQuiz = () => {
    currentQuiz.value = null
  }

    return {
      currentQuiz,
      isGenerating,
      generateQuiz,
      clearCurrentQuiz
    }
})