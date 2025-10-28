<script setup lang="ts">
import * as z from 'zod'
import type { FormSubmitEvent } from '@nuxt/ui'
import type { RegisterRequest } from '~/types/Auth'

definePageMeta({
  layout: 'auth'
})

const userStore = useUserStore()
const router = useRouter()

const isLoading = ref(false)
const errorMessage = ref('')

const schema = z
  .object({
    email: z.string().email('Invalid email address'),
    username: z
      .string()
      .min(3, 'Username must be at least 3 characters')
      .max(50, 'Username must not exceed 50 characters')
      .regex(
        /^[a-zA-Z0-9_]+$/,
        'Username can only contain letters, numbers, and underscores'
      ),
    password: z.string().min(8, 'Password must be at least 8 characters'),
    confirmPassword: z.string().min(1, 'Please confirm your password'),
    firstName: z
      .string()
      .min(1, 'First name is required')
      .max(255, 'First name is too long'),
    lastName: z.string().min(1, 'Last name is required').max(255, 'Last name is too long')
  })
  .refine(data => data.password === data.confirmPassword, {
    message: 'Passwords do not match',
    path: ['confirmPassword']
  })

type Schema = z.output<typeof schema>

const fields = ref([
  {
    name: 'email',
    type: 'email' as const,
    label: 'Email',
    placeholder: 'Enter your email',
    required: true
  },
  {
    name: 'username',
    type: 'text' as const,
    label: 'Username',
    placeholder: 'Choose a username',
    required: true
  },
  {
    name: 'firstName',
    type: 'text' as const,
    label: 'First Name',
    placeholder: 'Enter your first name',
    required: true
  },
  {
    name: 'lastName',
    type: 'text' as const,
    label: 'Last Name',
    placeholder: 'Enter your last name',
    required: true
  },
  {
    name: 'password',
    type: 'password' as const,
    label: 'Password',
    placeholder: 'Create a password',
    required: true
  },
  {
    name: 'confirmPassword',
    type: 'password' as const,
    label: 'Confirm Password',
    placeholder: 'Confirm your password',
    required: true
  }
])

async function onSubmit(payload: FormSubmitEvent<Schema>) {
  isLoading.value = true
  errorMessage.value = ''

  try {
    const request: RegisterRequest = {
      email: payload.data.email,
      username: payload.data.username,
      password: payload.data.password,
      confirmPassword: payload.data.confirmPassword,
      firstName: payload.data.firstName,
      lastName: payload.data.lastName
    }

    await userStore.register(request)

    router.push('/')
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
  } catch (error: any) {
    console.error('Registration failed:', error)

    // Handle different error types
    if (error?.data?.message) {
      errorMessage.value = error.data.message
    } else if (error?.response?.status === 409) {
      errorMessage.value = 'Email or username already exists'
    } else if (error?.response?.status === 429) {
      errorMessage.value = 'Too many registration attempts. Please try again later'
    } else {
      errorMessage.value = 'Registration failed. Please try again'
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
      :loading="isLoading"
      title="Create an account"
      icon="i-lucide-user-plus"
      @submit="onSubmit"
    >
      <template #description>
        Already have an account?
        <ULink
          to="/login"
          class="text-primary font-medium"
        >
          Sign in </ULink>.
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
        By signing up, you agree to our
        <ULink
          to="#"
          class="text-primary font-medium"
        >
          Terms of Service </ULink>.
      </template>
    </UAuthForm>
  </UPageCard>
</template>
