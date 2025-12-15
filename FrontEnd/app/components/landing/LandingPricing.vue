<script setup lang="ts">
import { BillingPeriod } from '~/types/Subscription'
import { SUBSCRIPTION_PLANS } from '~/constants/subscription'
import { UserRole } from '~/types/User'

const billingPeriod = ref<BillingPeriod>(BillingPeriod.Monthly)

const billingPeriodItems = [
  { label: 'Kuu', value: BillingPeriod.Monthly },
  { label: 'Aasta', value: BillingPeriod.Yearly }
]

// Estonian feature translations
const featureTranslations: Record<string, string> = {
  'Answer unlimited quizzes': 'Vasta piiramatul arvul küsimustikele',
  'Join multiple groups': 'Liitu mitme rühmaga',
  'Track your progress': 'Jälgi oma edu',
  'Receive instant feedback': 'Saa kohest tagasisidet',
  'AI-powered quiz generation': 'AI-põhine küsimustike genereerimine',
  '400 credits/month': '400 krediiti/kuu',
  '5 groups': '5 rühma',
  '30 students per group': '30 õpilast rühma kohta',
  '2,000 credits/month': '2000 krediiti/kuu',
  '25 groups': '25 rühma',
  '200 students per group': '200 õpilast rühma kohta',
  '2× top-up credits bonus': '2× lisakrediitide boonus',
  'Priority support': 'Prioriteetne tugi'
}

const nameTranslations: Record<string, string> = {
  Student: 'Õpilane',
  Basic: 'Põhiline',
  Premium: 'Premium'
}

const descriptionTranslations: Record<string, string> = {
  'For students who want to answer quizzes and be part of a group':
    'Õpilastele, kes soovivad vastata küsimustikele ja olla osa rühmast',
  'Perfect for individual teachers getting started':
    'Ideaalne üksikutele õpetajatele, kes alustavad',
  'For professional teachers with larger classes':
    'Professionaalsetele õpetajatele suuremate klassidega'
}

const plans = computed(() =>
  SUBSCRIPTION_PLANS.filter(plan => plan.tier !== UserRole.Admin).map(plan => {
    const price =
      billingPeriod.value === BillingPeriod.Monthly
        ? plan.price.monthly
        : plan.price.yearly

    return {
      title: nameTranslations[plan.name] || plan.name,
      description: descriptionTranslations[plan.description] || plan.description,
      price: price === 0 ? 'Tasuta' : `€${price}`,
      billing:
        price > 0
          ? billingPeriod.value === BillingPeriod.Monthly
            ? '/kuu'
            : '/aasta'
          : undefined,
      features: plan.features.map(f => featureTranslations[f] || f),
      scale: plan.popular,
      highlight: plan.popular,
      badge: plan.popular ? { label: 'Kõige populaarsem' } : undefined,
      button: {
        label: 'Vali plaan',
        to: `/register?plan=${plan.tier}`
      }
    }
  })
)
</script>

<template>
  <section
    id="pricing"
    class="py-20 md:py-32"
  >
    <UContainer>
      <div class="text-center mb-16">
        <h2 class="text-3xl md:text-4xl font-bold mb-4">
          Lihtne ja läbipaistev hinnakiri
        </h2>
        <p class="text-lg text-gray-600 dark:text-gray-400 max-w-2xl mx-auto mb-8">
          Vali endale sobiv plaan. Alusta tasuta, täienda vajadusel.
        </p>

        <div class="flex items-center justify-center gap-3">
          <UTabs
            v-model="billingPeriod"
            :items="billingPeriodItems"
            :content="false"
            size="sm"
          />
          <UBadge
            color="success"
            size="sm"
            label="Säästa 20%"
          />
        </div>
      </div>

      <UPricingPlans
        :plans="plans"
        scale
      />
    </UContainer>
  </section>
</template>
