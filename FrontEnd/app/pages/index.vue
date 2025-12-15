<script setup lang="ts">
definePageMeta({
  layout: 'landing'
})

useSeoMeta({
  title: 'Recall - AI-põhine küsimustike generaator õpilastele',
  description:
    'Loo kohandatud küsimustikke oma õppematerjalidest AI abil. Ideaalne õpilastele, kes soovivad õppida nutikamalt.',
  ogTitle: 'Recall - AI-põhine küsimustike generaator',
  ogDescription: 'Muuda oma õppematerjalid interaktiivseteks küsimustikeks AI abil',
  twitterCard: 'summary_large_image'
})
</script>

<template>
  <div>
    <LandingHeader />

    <main>
      <LandingHero />
      <LandingFeatures />
      <LandingHowItWorks />
      <LandingPricing />
      <LandingTestimonials />
      <LandingCTA />
    </main>

    <LandingFooter />
  </div>
</template>
