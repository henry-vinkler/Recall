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

const defaultToastMessages: Record<string, ToastConfig> = {
  addDocument: {
    title: 'Document added',
    description: 'Successfully added new document',
    color: 'success',
    icon: 'i-lucide-plus-circle'
  },
  deleteDocument: {
    title: 'Document deleted',
    description: 'Successfully deleted document',
    color: 'error',
    icon: 'i-lucide-trash-2'
  },
  updateDocument: {
    title: 'Item updated',
    description: 'Successfully updated document',
    color: 'info',
    icon: 'i-lucide-edit'
  }
}

function createToastPlugin() {
  return ({ store }: PiniaPluginContext) => {
    store.$onAction(({ name, after, onError }) => {
      after(() => {
        const toastConfig = defaultToastMessages[name]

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
        const toast = useToast()
        const errorMessage = error instanceof Error ? error.message : 'Unknown error'

        toast.add({
          title: 'Action failed',
          description: `Failed to execute ${name}: ${errorMessage}`,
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
