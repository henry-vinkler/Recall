<script setup lang="ts">
const scrollToSection = (sectionId: string) => {
  const element = document.getElementById(sectionId)
  if (element) {
    element.scrollIntoView({ behavior: 'smooth' })
  }
}
</script>

<template>
  <section class="py-20 md:py-32 relative overflow-hidden">
    <!-- Gradient background -->
    <div
      class="absolute inset-0 bg-gradient-to-br from-primary-500 to-blue-600 dark:from-primary-600 dark:to-blue-700"
    />

    <UContainer class="relative z-10">
      <UCard
        class="text-center max-w-3xl mx-auto bg-white/95 dark:bg-gray-900/95 backdrop-blur-sm"
      >
        <div class="py-8">
          <h2 class="text-3xl md:text-4xl font-bold mb-4">Valmis oma õppimist muutma?</h2>
          <p class="text-lg text-gray-600 dark:text-gray-400 mb-8">
            Liitu sadade õpilastega, kes juba kasutavad Recall'i
          </p>

          <div class="flex flex-col sm:flex-row gap-4 justify-center">
            <UButton
              to="/register?plan=0"
              size="xl"
              label="Alusta täna tasuta"
              icon="i-lucide-rocket"
              trailing
            />
            <UButton
              size="xl"
              variant="outline"
              color="neutral"
              label="Vaata hindu"
              icon="i-lucide-tag"
              @click="scrollToSection('pricing')"
            />
          </div>

          <!-- Additional trust indicator -->
          <p class="mt-6 text-sm text-gray-600 dark:text-gray-400">
            Krediitkaart pole vajalik • Tühista igal ajal
          </p>
        </div>
      </UCard>
    </UContainer>
  </section>
</template>
