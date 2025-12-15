<script setup lang="ts">
const scrollToSection = (sectionId: string) => {
  const element = document.getElementById(sectionId)
  if (element) {
    element.scrollIntoView({ behavior: 'smooth' })
  }
}
</script>

<template>
  <section class="relative py-20 md:py-32 overflow-hidden">
    <!-- Background gradient -->
    <div
      class="absolute inset-0 bg-linear-to-br from-primary-50 to-blue-50 dark:from-primary-950 dark:to-blue-950 opacity-50"
    />

    <UContainer class="relative">
      <div class="grid lg:grid-cols-2 gap-12 items-center">
        <!-- Left: Content -->
        <div class="text-center lg:text-left">
          <UBadge
            color="primary"
            variant="subtle"
            size="lg"
            class="mb-6"
          >
            Krediitkaart pole vajalik
          </UBadge>

          <h1
            class="text-4xl md:text-5xl lg:text-6xl font-bold mb-6 bg-linear-to-r from-gray-900 to-gray-600 dark:from-white dark:to-gray-300 bg-clip-text text-transparent"
          >
            Loo AI-põhised küsimustikud oma sisust minutitega
          </h1>

          <p
            class="text-lg md:text-xl text-gray-600 dark:text-gray-400 mb-8 max-w-2xl mx-auto lg:mx-0"
          >
            Recall aitab õpilastel ja õpetajatel luua nutikaid küsimustikke mis tahes
            õppematerjalist. Kasuta AI-d, et õppimine oleks tõhusam ja lõbusam.
          </p>

          <div class="flex flex-col sm:flex-row gap-4 justify-center lg:justify-start">
            <UButton
              to="/register?plan=0"
              size="xl"
              label="Alusta tasuta"
              icon="i-lucide-rocket"
              trailing
            />
            <UButton
              size="xl"
              variant="outline"
              color="neutral"
              label="Vaata, kuidas töötab"
              icon="i-lucide-play-circle"
              @click="scrollToSection('features')"
            />
          </div>

          <!-- Trust indicators -->
          <div
            class="mt-8 flex flex-wrap gap-6 justify-center lg:justify-start text-sm text-gray-600 dark:text-gray-400"
          >
            <div class="flex items-center gap-2">
              <UIcon
                name="i-lucide-check-circle"
                class="text-primary"
              />
              <span>Tasuta alustamine</span>
            </div>
            <div class="flex items-center gap-2">
              <UIcon
                name="i-lucide-check-circle"
                class="text-primary"
              />
              <span>AI-põhine</span>
            </div>
            <div class="flex items-center gap-2">
              <UIcon
                name="i-lucide-check-circle"
                class="text-primary"
              />
              <span>Lihtne kasutada</span>
            </div>
          </div>
        </div>

        <!-- Right: Hero Image -->
        <div class="relative">
          <div
            class="relative rounded-2xl overflow-hidden shadow-2xl border border-gray-200 dark:border-gray-800"
          >
            <img
              src="/images/quiz-editor.png"
              alt="Recall küsimustike redaktor"
              class="w-full h-auto"
              loading="eager"
            >
          </div>

          <!-- Decorative elements -->
          <div
            class="absolute -top-4 -right-4 w-72 h-72 bg-primary-200 dark:bg-primary-800 rounded-full blur-3xl opacity-20"
          />
          <div
            class="absolute -bottom-4 -left-4 w-72 h-72 bg-blue-200 dark:bg-blue-800 rounded-full blur-3xl opacity-20"
          />
        </div>
      </div>
    </UContainer>
  </section>
</template>
