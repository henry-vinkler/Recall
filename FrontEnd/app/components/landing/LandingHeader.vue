<script setup lang="ts">
const scrollToSection = (sectionId: string) => {
  const element = document.getElementById(sectionId)
  if (element) {
    element.scrollIntoView({ behavior: 'smooth' })
  }
}
</script>

<template>
  <header
    class="sticky top-0 z-50 bg-background/80 backdrop-blur-md border-b border-gray-200 dark:border-gray-800"
  >
    <UContainer>
      <div class="flex items-center justify-between h-16">
        <!-- Logo -->
        <NuxtLink
          to="/"
          class="flex items-center gap-2"
        >
          <RecallLogo size="size-8" />
          <span class="font-semibold text-lg">Recall</span>
        </NuxtLink>

        <!-- Navigation - Hidden on mobile -->
        <nav class="hidden md:flex items-center gap-6">
          <button
            class="text-sm text-gray-600 dark:text-gray-400 hover:text-primary transition-colors"
            @click="scrollToSection('features')"
          >
            Funktsioonid
          </button>
          <button
            class="text-sm text-gray-600 dark:text-gray-400 hover:text-primary transition-colors"
            @click="scrollToSection('how-it-works')"
          >
            Kuidas töötab
          </button>
          <button
            class="text-sm text-gray-600 dark:text-gray-400 hover:text-primary transition-colors"
            @click="scrollToSection('pricing')"
          >
            Hinnakiri
          </button>
        </nav>

        <!-- Auth Buttons -->
        <div class="flex items-center gap-3">
          <UButton
            to="/login"
            variant="ghost"
            color="neutral"
            label="Logi sisse"
            class="hidden sm:inline-flex"
          />
          <UButton
            to="/register?plan=1"
            label="Alusta tasuta"
            icon="i-lucide-arrow-right"
            trailing
          />
        </div>
      </div>
    </UContainer>
  </header>
</template>
