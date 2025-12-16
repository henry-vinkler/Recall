<script setup lang="ts">
import * as z from 'zod'
import type { FormSubmitEvent } from '@nuxt/ui'

definePageMeta({
  layout: 'auth'
})

const userStore = useUserStore()
const router = useRouter()

const isLoading = ref(false)
const errorMessage = ref('')

const schema = z.object({
  emailOrUsername: z.string().min(1, 'Email or username is required'),
  password: z.string().min(8, 'Must be at least 8 characters')
})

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

type Schema = z.output<typeof schema>

async function onSubmit(payload: FormSubmitEvent<Schema>) {
  isLoading.value = true
  errorMessage.value = ''

  try {
    await userStore.login({
      emailOrUsername: payload.data.emailOrUsername,
      password: payload.data.password
    })
    router.push('/dashboard')
  } catch (error: unknown) {
    const err = error as { data?: { message?: string }, response?: { status?: number } }

    if (err?.data?.message) {
      errorMessage.value = err.data.message
    } else if (err?.response?.status === 401) {
      errorMessage.value = 'Invalid email/username or password'
    } else if (err?.response?.status === 429) {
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
      title="Tere tulemast tagasi!"
      icon="i-lucide-lock"
      @submit="onSubmit"
    >
      <template #description>
        Sul ei ole kontot?
        <ULink
          to="/#pricing"
          class="text-primary font-medium"
        >
          Registreeru </ULink>.
      </template>
      <template #password-hint>
        <ULink
          to="#"
          class="text-primary font-medium"
          tabindex="-1"
        >
          Unustasid parooli?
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
        Registreerudes nõustud meie
        <ULink
          to="#"
          class="text-primary font-medium"
        >Teenuste Tingimustega</ULink>.
      </template>
    </UAuthForm>
  </UPageCard>
</template>
