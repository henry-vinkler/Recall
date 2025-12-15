<script setup lang="ts">
const features = [
  {
    icon: 'i-lucide-sparkles',
    title: 'Nutikas küsimustike loomine',
    description:
      'Laadi üles oma materjal ja lase AI-l automaatselt asjakohaseid küsimusi genereerida'
  },
  {
    icon: 'i-lucide-file-text',
    title: 'Sinu sisu, sinu küsimustikud',
    description: 'Loo küsimustikke PDF-idest, dokumentidest või kleebi oma tekst'
  },
  {
    icon: 'i-lucide-users',
    title: 'Õpige koos',
    description: 'Jaga küsimustikke rühmadega ja jälgi ühist edenemist'
  },
  {
    icon: 'i-lucide-chart-bar',
    title: 'Jälgi oma edu',
    description:
      'Saa kohest tagasisidet ja üksikasjalikku analüütikat oma soorituse kohta'
  }
]
</script>

<template>
  <section
    id="features"
    class="py-20 md:py-32"
  >
    <UContainer>
      <div class="text-center mb-16">
        <h2 class="text-3xl md:text-4xl font-bold mb-4">Miks valida Recall?</h2>
        <p class="text-lg text-gray-600 dark:text-gray-400 max-w-2xl mx-auto">
          Kõik, mida vajad tõhusaks õppimiseks ühes kohas
        </p>
      </div>

      <div class="grid md:grid-cols-2 lg:grid-cols-4 gap-6">
        <UCard
          v-for="(feature, index) in features"
          :key="index"
          variant="soft"
          class="hover:shadow-lg transition-shadow"
        >
          <template #header>
            <div class="flex items-start gap-4">
              <div class="p-3 rounded-lg bg-primary-100 dark:bg-primary-900">
                <UIcon
                  :name="feature.icon"
                  class="w-6 h-6 text-primary"
                />
              </div>
            </div>
          </template>

          <div>
            <h3 class="font-semibold mb-2">
              {{ feature.title }}
            </h3>
            <p class="text-sm text-gray-600 dark:text-gray-400">
              {{ feature.description }}
            </p>
          </div>
        </UCard>
      </div>
    </UContainer>
  </section>
</template>
