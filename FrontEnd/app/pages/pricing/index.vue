<script setup lang="ts">
import { BillingPeriod } from '~/types/Subscription'
import { SUBSCRIPTION_PLANS } from '~/constants/subscription'

definePageMeta({
  layout: 'auth'
})

const router = useRouter()
const billingPeriod = ref<BillingPeriod>(BillingPeriod.Monthly)

const billingPeriodItems = [
  { label: 'Monthly', value: BillingPeriod.Monthly },
  { label: 'Yearly', value: BillingPeriod.Yearly }
]

const plans = computed(() =>
  SUBSCRIPTION_PLANS.filter(plan => plan.tier !== UserRole.Admin).map(plan => {
    const price =
      billingPeriod.value === BillingPeriod.Monthly
        ? plan.price.monthly
        : plan.price.yearly

    return {
      title: plan.name,
      description: plan.description,
      price: price === 0 ? 'Free' : `€${price}`,
      billing: price > 0 ? `/${billingPeriod.value}` : undefined,
      features: plan.features,
      scale: plan.popular,
      highlight: plan.popular,
      badge: plan.popular ? { label: 'Most Popular' } : undefined,
      button: {
        label: 'Select Plan',
        onClick: () => {
          router.push({ path: '/register', query: { plan: plan.tier } })
        }
      }
    }
  })
)
</script>

<template>
  <UPageCard class="w-full max-w-5xl mx-auto">
    <div class="mb-4">
      <UButton
        icon="i-lucide-arrow-left"
        label="Back to Login"
        variant="ghost"
        color="neutral"
        @click="router.push('/login')"
      />
    </div>

    <div class="text-center mb-6">
      <h1 class="text-3xl font-bold mb-2">Choose Your Plan</h1>
      <p class="text-sm text-muted">Select the perfect plan for your teaching needs</p>

      <div class="mt-4 flex items-center justify-center gap-3">
        <UTabs
          v-model="billingPeriod"
          :items="billingPeriodItems"
          :content="false"
          size="sm"
        />
        <UBadge
          color="success"
          size="sm"
          label="Save 20%"
        />
      </div>
    </div>

    <UPricingPlans
      :plans="plans"
      scale
    />
  </UPageCard>
</template>
