import type { PiniaPluginContext, Pinia } from 'pinia'

declare module 'pinia' {
  export interface PiniaCustomProperties {
    $toast: (config: ToastConfig) => void
  }
}

interface ToastConfig {
  title: string
  description?: string
  color?: 'primary' | 'secondary' | 'success' | 'info' | 'warning' | 'error' | 'neutral'
  icon?: string
}

const successMessage: ToastConfig = {
  title: '',
  description: '',
  color: 'success',
  icon: 'i-lucide-check-circle'
}

const errorMessage: ToastConfig = {
  title: 'Midagi läks valesti',
  description: 'Tegevus ebaõnnestus.',
  color: 'error',
  icon: 'i-lucide-alert-circle'
}

const userMessages: Record<string, ToastConfig> = {
  register: {
    ...successMessage,
    title: 'Registreerimine',
    description: 'Konto on edukalt loodud!'
  },
  registerError: {
    ...errorMessage,
    title: 'Registreerimine',
    description: 'Registreerimine ebaõnnestus.'
  },
  login: {
    ...successMessage,
    title: 'Sisselogimine õnnestus',
    description: 'Oled edukalt sisse logitud!'
  },
  loginError: {
    ...errorMessage,
    title: 'Sisselogimine ebaõnnestus',
    description: 'Palun kontrolli oma kasutajanime ja parooli.'
  },
  logout: {
    ...successMessage,
    title: 'Logi välja',
    description: 'Oled  edukalt välja logitud!'
  },
  logoutError: {
    ...errorMessage,
    title: 'Viga',
    description: 'Väljalogimine ebaõnnestus.'
  }
}

const quizMessages: Record<string, ToastConfig> = {
  generateQuiz: {
    ...successMessage,
    title: 'Küsimused genereeritud',
    description: 'Küsimused on edukalt genereeritud!'
  },
  generateQuizError: {
    ...errorMessage,
    description: 'Küsimuste genereerimine ebaõnnestus.'
  },
  saveQuiz: {
    ...successMessage,
    title: 'Küsimused salvestatud',
    description: 'Küsimused on edukalt andmebaasi salvestatud!'
  },
  saveQuizError: {
    ...errorMessage,
    description: 'Küsimuste salvestamine ebaõnnestus.'
  }
}

const quizSourceMessages: Record<string, ToastConfig> = {
  addQuizSource: {
    title: 'Allikas lisatud',
    description: 'Küsimuste allikas on edukalt lisatud!',
    color: 'success',
    icon: 'i-lucide-plus-circle'
  },
  addQuizSourceError: {
    ...errorMessage,
    description: 'Allika lisamine ebaõnnestus.'
  },
  deleteQuizSource: {
    title: 'Allikas kustutatud',
    description: 'Küsimuste alusdokument on edukalt kustutatud!',
    color: 'warning',
    icon: 'i-lucide-trash-2'
  },
  deleteQuizSourceError: {
    ...errorMessage,
    description: 'Allika kustutamine ebaõnnestus.'
  },
  updateQuizSource: {
    title: 'Allikas uuendatud',
    description: 'Allika andmed on edukalt uuendatud!',
    color: 'info',
    icon: 'i-lucide-edit'
  },
  updateQuizSourceError: {
    ...errorMessage,
    description: 'Allika uuendamine ebaõnnestus.'
  }
}

const allMessages = { ...quizSourceMessages, ...quizMessages, ...userMessages }

function createToastPlugin() {
  return ({ store }: PiniaPluginContext) => {
    store.$onAction(({ name, after, onError }) => {
      after(() => {
        const toastConfig = allMessages[name]

        if (toastConfig) {
          const toast = useToast()

          toast.add({
            title: toastConfig.title,
            description: toastConfig.description,
            color: toastConfig.color,
            icon: toastConfig.icon
          })
        }
      })

      onError((error: unknown) => {
        const toastConfig = allMessages[`${name}Error`]

        const toast = useToast()
        const errorMessage = error instanceof Error ? error.message : 'Unknown error'

        toast.add({
          title: toastConfig?.title || 'Action failed',
          description:
            toastConfig?.description || `Failed to execute ${name}: ${errorMessage}`,
          color: 'error',
          icon: 'i-lucide-alert-circle'
        })
      })
    })

    return {
      // Add a method to show custom toasts from within stores
      $toast: (config: ToastConfig) => {
        const toast = useToast()
        toast.add(config)
      }
    }
  }
}

export default defineNuxtPlugin(({ $pinia }) => {
  ;($pinia as Pinia).use(createToastPlugin())
})
