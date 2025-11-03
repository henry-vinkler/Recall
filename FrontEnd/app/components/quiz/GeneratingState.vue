<template>
  <UCard
    variant="soft"
    class="flex flex-col justify-center h-full"
    :ui="{
      body: 'flex flex-col items-center gap-4 justify-center h-full'
    }"
  >
    <UIcon
      name="i-lucide-loader-2"
      class="text-4xl text-primary animate-spin"
    />
    <h3 class="text-lg font-medium">Küsimuste genereerimine...</h3>
    <p class="text-sm text-gray-500 text-center max-w-sm">
      Palun oota, AI analüüsib materjali ja koostab küsimusi.
    </p>
  </UCard>
</template>
