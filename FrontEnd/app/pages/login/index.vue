<script setup lang="ts">
import * as z from 'zod'
import type { FormSubmitEvent } from '@nuxt/ui'
import type { LoginRequest } from '~/types/Auth'

definePageMeta({
  layout: 'auth'
})

const userStore = useUserStore()
const toast = useToast()
const router = useRouter()

const isLoading = ref(false)
const errorMessage = ref('')

const fields = ref([
  {
    name: 'emailOrUsername',
    type: 'text' as const,
    label: 'Email or Username',
    placeholder: 'Enter your email or username',
    required: true
  },
  {
    name: 'password',
    label: 'Password',
    type: 'password' as const,
    placeholder: 'Enter your password',
    required: true
  },
  {
    name: 'remember',
    label: 'Remember me',
    type: 'checkbox' as const
  }
])

// const providers = [
//   {
//     label: 'Google',
//     icon: 'i-simple-icons-google',
//     onClick: () => {
//       toast.add({ title: 'Google', description: 'Google login coming soon' })
//     }
//   },
//   {
//     label: 'GitHub',
//     icon: 'i-simple-icons-github',
//     onClick: () => {
//       toast.add({ title: 'GitHub', description: 'GitHub login coming soon' })
//     }
//   }
// ]

const schema = z.object({
  emailOrUsername: z.string().min(1, 'Email or username is required'),
  password: z
    .string({ message: 'Password is required' })
    .min(8, 'Must be at least 8 characters')
})

type Schema = z.output<typeof schema>

async function onSubmit(payload: FormSubmitEvent<Schema>) {
  isLoading.value = true
  errorMessage.value = ''

  try {
    const request: LoginRequest = {
      emailOrUsername: payload.data.emailOrUsername,
      password: payload.data.password
    }

    await userStore.login(request)

    router.push('/')
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
  } catch (error: any) {
    console.error('Login failed:', error)

    if (error?.data?.message) {
      errorMessage.value = error.data.message
    } else if (error?.response?.status === 401) {
      errorMessage.value = 'Invalid email/username or password'
    } else if (error?.response?.status === 429) {
      errorMessage.value = 'Too many login attempts. Please try again later'
    } else {
      errorMessage.value = 'Login failed. Please try again'
    }
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <UPageCard class="w-full max-w-md">
    <UAuthForm
      :schema="schema"
      :fields="fields"
      title="Welcome back!"
      icon="i-lucide-lock"
      @submit="onSubmit"
    >
      <template #description>
        Don't have an account?
        <ULink
          to="/register"
          class="text-primary font-medium"
        >
          Sign up </ULink>.
      </template>
      <template #password-hint>
        <ULink
          to="#"
          class="text-primary font-medium"
          tabindex="-1"
        >
          Forgot password?
        </ULink>
      </template>
      <template
        v-if="errorMessage"
        #validation
      >
        <UAlert
          color="error"
          icon="i-lucide-alert-circle"
          :title="errorMessage"
        />
      </template>
      <template #footer>
        By signing in, you agree to our
        <ULink
          to="#"
          class="text-primary font-medium"
        >Terms of Service</ULink>.
      </template>
    </UAuthForm>
  </UPageCard>
</template>
