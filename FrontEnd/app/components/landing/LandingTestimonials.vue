<script setup lang="ts">
const testimonials = [
  {
    name: 'Marta K.',
    role: 'TalTechi tudeng',
    initials: 'MK',
    quote:
      'Recall on muutnud minu õppimise täiesti! AI genereerib täpselt sellised küsimused, mida eksamil võiks tulla.'
  },
  {
    name: 'Jaan P.',
    role: 'Õpetaja',
    initials: 'JP',
    quote:
      'Säästan tunde aega küsimustike loomisel. Õpilased on rohkem kaasatud ja tulemused on paranenud.'
  },
  {
    name: 'Liis M.',
    role: 'Gümnaasiumiõpilane',
    initials: 'LM',
    quote:
      'Rühmatöö funktsioon on suurepärane! Saame sõpradega koos õppida ja võrrelda tulemusi.'
  }
]
</script>

<template>
  <section class="py-20 md:py-32 bg-gray-50 dark:bg-gray-900">
    <UContainer>
      <div class="text-center mb-16">
        <h2 class="text-3xl md:text-4xl font-bold mb-4">Mida meie kasutajad ütlevad</h2>
        <p class="text-lg text-gray-600 dark:text-gray-400 max-w-2xl mx-auto">
          Liitu sadade rahulolevatest õpilastest ja õpetajatest
        </p>
      </div>

      <div class="grid md:grid-cols-3 gap-6 max-w-6xl mx-auto">
        <UCard
          v-for="(testimonial, index) in testimonials"
          :key="index"
          variant="outline"
          class="hover:shadow-lg transition-shadow"
        >
          <div class="flex flex-col gap-4">
            <!-- Quote -->
            <div class="relative">
              <UIcon
                name="i-lucide-quote"
                class="absolute -top-2 -left-2 w-8 h-8 text-primary opacity-20"
              />
              <p class="text-gray-700 dark:text-gray-300 italic relative z-10">
                "{{ testimonial.quote }}"
              </p>
            </div>

            <!-- Author -->
            <div
              class="flex items-center gap-3 pt-4 border-t border-gray-200 dark:border-gray-800"
            >
              <UAvatar
                :alt="testimonial.name"
                size="md"
              >
                {{ testimonial.initials }}
              </UAvatar>
              <div>
                <p class="font-semibold text-sm">
                  {{ testimonial.name }}
                </p>
                <p class="text-xs text-gray-600 dark:text-gray-400">
                  {{ testimonial.role }}
                </p>
              </div>
            </div>
          </div>
        </UCard>
      </div>
    </UContainer>
  </section>
</template>
