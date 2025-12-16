<script setup lang="ts">
import * as z from 'zod'
import type { FormSubmitEvent } from '@nuxt/ui'
import { SUBSCRIPTION_PLANS } from '~/constants/subscription'

definePageMeta({
  layout: 'auth'
})

const userStore = useUserStore()
const router = useRouter()
const route = useRoute()

if (!route.query.plan) {
  navigateTo('/pricing')
}

const isLoading = ref(false)
const errorMessage = ref('')
const selectedPlan = ref<UserRole>(
  route.query.plan ? (parseInt(route.query.plan as string) as UserRole) : UserRole.Basic
)

const nameTranslations: Record<string, string> = {
  Student: 'Õpilane',
  Basic: 'Tavaline',
  Premium: 'Premium'
}

const selectedPlanName = computed(() => {
  const plan = SUBSCRIPTION_PLANS.find(p => p.tier === selectedPlan.value)
  const name = plan?.name || 'Basic'
  return nameTranslations[name] || name
})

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
    await userStore.register({
      email: payload.data.email,
      username: payload.data.username,
      password: payload.data.password,
      confirmPassword: payload.data.confirmPassword,
      firstName: payload.data.firstName,
      lastName: payload.data.lastName,
      role: selectedPlan.value
    })

    router.push('/dashboard')
  } catch (error: unknown) {
    const err = error as { data?: { message?: string }, response?: { status?: number } }

    if (err?.data?.message) {
      errorMessage.value = err.data.message
    } else if (err?.response?.status === 409) {
      errorMessage.value = 'Email or username already exists'
    } else if (err?.response?.status === 429) {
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
  <UPageCard class="w-full max-w-2xl mx-auto">
    <div class="mb-6">
      <UButton
        icon="i-lucide-arrow-left"
        label="Tagasi"
        variant="ghost"
        color="neutral"
        @click="router.push('/#pricing')"
      />
    </div>

    <UAuthForm
      :title="`Liitu ${selectedPlanName} paketiga`"
      :schema="schema"
      :fields="fields"
      :loading="isLoading"
      :submit="{ label: 'Create Account' }"
      @submit="onSubmit"
    >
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
        >Terms of Service</ULink>.
      </template>
    </UAuthForm>
  </UPageCard>
</template>
