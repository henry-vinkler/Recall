<script setup lang="ts">
const currentYear = new Date().getFullYear()

const footerLinks = {
  product: [
    { label: 'Funktsioonid', to: '#features' },
    { label: 'Hinnakiri', to: '#pricing' },
    { label: 'Kuidas töötab', to: '#how-it-works' }
  ],
  legal: [
    { label: 'Privaatsuspoliitika', to: '#' },
    { label: 'Kasutustingimused', to: '#' }
  ],
  support: [
    { label: 'Abi', to: '#' },
    { label: 'Kontakt', to: '#' }
  ]
}

const scrollToSection = (sectionId: string) => {
  if (sectionId.startsWith('#')) {
    const element = document.getElementById(sectionId.substring(1))
    if (element) {
      element.scrollIntoView({ behavior: 'smooth' })
    }
  }
}
</script>

<template>
  <footer
    class="border-t border-gray-200 dark:border-gray-800 bg-gray-50 dark:bg-gray-900"
  >
    <UContainer>
      <div class="py-12">
        <div class="grid md:grid-cols-4 gap-8 mb-8">
          <!-- Brand -->
          <div class="md:col-span-1">
            <div class="flex items-center gap-2 mb-3">
              <RecallLogo size="size-8" />
              <span class="font-semibold text-lg">Recall</span>
            </div>
            <p class="text-sm text-gray-600 dark:text-gray-400">
              AI-põhine õppimisplatvorm
            </p>
          </div>

          <!-- Product Links -->
          <div>
            <h3 class="font-semibold mb-3">Toode</h3>
            <ul class="space-y-2">
              <li
                v-for="link in footerLinks.product"
                :key="link.label"
              >
                <button
                  class="text-sm text-gray-600 dark:text-gray-400 hover:text-primary transition-colors"
                  @click="scrollToSection(link.to)"
                >
                  {{ link.label }}
                </button>
              </li>
            </ul>
          </div>

          <!-- Legal Links -->
          <div>
            <h3 class="font-semibold mb-3">Õiguslik</h3>
            <ul class="space-y-2">
              <li
                v-for="link in footerLinks.legal"
                :key="link.label"
              >
                <NuxtLink
                  :to="link.to"
                  class="text-sm text-gray-600 dark:text-gray-400 hover:text-primary transition-colors"
                >
                  {{ link.label }}
                </NuxtLink>
              </li>
            </ul>
          </div>

          <!-- Support Links -->
          <div>
            <h3 class="font-semibold mb-3">Tugi</h3>
            <ul class="space-y-2">
              <li
                v-for="link in footerLinks.support"
                :key="link.label"
              >
                <NuxtLink
                  :to="link.to"
                  class="text-sm text-gray-600 dark:text-gray-400 hover:text-primary transition-colors"
                >
                  {{ link.label }}
                </NuxtLink>
              </li>
            </ul>
          </div>
        </div>

        <!-- Copyright -->
        <div class="pt-8 border-t border-gray-200 dark:border-gray-800">
          <p class="text-sm text-center text-gray-600 dark:text-gray-400">
            © {{ currentYear }} Recall. Kõik õigused kaitstud.
          </p>
        </div>
      </div>
    </UContainer>
  </footer>
</template>
