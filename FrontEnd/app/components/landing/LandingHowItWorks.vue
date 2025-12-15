<script setup lang="ts">
const steps = [
  {
    number: 1,
    title: 'Laadi üles oma sisu',
    description: 'Vali PDF, dokument või kleebi tekst, millest soovid küsimustikku luua'
  },
  {
    number: 2,
    title: 'AI genereerib küsimused',
    description: 'Meie AI analüüsib sisu ja loob automaatselt asjakohaseid küsimusi'
  },
  {
    number: 3,
    title: 'Alusta õppimist',
    description: 'Vasta küsimustele, jälgi tulemusi ja jaga rühmadega'
  }
]
</script>

<template>
  <section
    id="how-it-works"
    class="py-20 md:py-32 bg-gray-50 dark:bg-gray-900"
  >
    <UContainer>
      <div class="text-center mb-16">
        <h2 class="text-3xl md:text-4xl font-bold mb-4">Kuidas see töötab?</h2>
        <p class="text-lg text-gray-600 dark:text-gray-400 max-w-2xl mx-auto">
          Kolm lihtsat sammu küsimustike loomiseks
        </p>
      </div>

      <div class="grid md:grid-cols-3 gap-8 max-w-5xl mx-auto">
        <div
          v-for="step in steps"
          :key="step.number"
          class="relative"
        >
          <UCard variant="soft">
            <div class="text-center">
              <!-- Step number badge -->
              <div
                class="inline-flex items-center justify-center w-12 h-12 rounded-full bg-primary text-white font-bold text-xl mb-4"
              >
                {{ step.number }}
              </div>

              <h3 class="font-semibold text-lg mb-3">
                {{ step.title }}
              </h3>

              <p class="text-sm text-gray-600 dark:text-gray-400">
                {{ step.description }}
              </p>
            </div>
          </UCard>

          <!-- Connecting arrow (hidden on mobile and last item) -->
          <div
            v-if="step.number < 3"
            class="hidden md:block absolute top-1/2 -right-4 transform -translate-y-1/2"
          >
            <UIcon
              name="i-lucide-arrow-right"
              class="w-6 h-6 text-primary"
            />
          </div>
        </div>
      </div>
    </UContainer>
  </section>
</template>
