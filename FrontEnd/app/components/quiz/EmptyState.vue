<script setup lang="ts">
const MAX_QUESTIONS = 99
const MIN_QUESTIONS = 1

const emit = defineEmits<{
  'generate-quiz': [
    settings: {
      questionCount: number
      difficulty: number
      language: string
      creativity: number
    }
  ]
}>()

const formState = ref({
  questionCount: 10,
  difficulty: 1,
  language: 'et',
  creativity: 0.5
})

const languageOptions = [
  { label: 'Eesti', value: 'et', icon: 'i-circle-flags-ee' },
  { label: 'English', value: 'en', icon: 'i-circle-flags-gb' },
  { label: 'Русский', value: 'ru', icon: 'i-circle-flags-ru' }
]

const creativityLabel = computed(() => {
  if (formState.value.creativity < 0.33) return 'Täpne ja range'
  if (formState.value.creativity < 0.67) return 'Tasakaalustatud'
  return 'Loov ja kujundlik'
})

const creativityColor = computed(() => {
  if (formState.value.creativity < 0.33) return 'warning'
  if (formState.value.creativity < 0.67) return 'info'
  return 'success'
})

const difficultyLabels = ['Lihtne', 'Keskmine', 'Raske']
const difficultyColors = ['success', 'info', 'warning'] as const

const difficultyLabel = computed(() => difficultyLabels[formState.value.difficulty])
const difficultyColor = computed(() => difficultyColors[formState.value.difficulty])

const incrementQuestions = () => {
  if (formState.value.questionCount < MAX_QUESTIONS) {
    formState.value.questionCount++
  }
}

const decrementQuestions = () => {
  if (formState.value.questionCount > MIN_QUESTIONS) {
    formState.value.questionCount--
  }
}

const handleGenerate = () => {
  emit('generate-quiz', formState.value)
}

const handleCreateEmpty = () => {
  emit('generate-quiz', {
    questionCount: 0,
    difficulty: 0,
    language: 'et',
    creativity: 0
  })
}
</script>

<template>
  <UCard
    variant="soft"
    :ui="{
      root: 'flex flex-col justify-center h-full sm:px-4',
      header: 'border-none',
      body: 'space-y-6'
    }"
  >
    <template #header>
      <div class="flex items-center justify-center gap-2">
        <UIcon
          name="i-lucide-pen"
          size="22"
        />
        <h3 class="font-semibold text-xl">Küsimustiku seaded</h3>
      </div>
    </template>

    <template #default>
      <div class="flex sm:gap-8 gap-4 w-full sm:flex-row sm:flex-wrap flex-col">
        <UFormField
          label="Küsimusi"
          name="questionCount"
          class="sm:w-1/3 w-full"
        >
          <div class="flex items-center gap-2">
            <UButton
              icon="i-lucide-minus"
              color="neutral"
              variant="soft"
              :disabled="formState.questionCount <= MIN_QUESTIONS"
              @click="decrementQuestions"
            />
            <UInput
              v-model.number="formState.questionCount"
              type="number"
              variant="soft"
              class="w-full sm:min-w-10 sm:max-w-20 [&_input::-webkit-outer-spin-button]:appearance-none [&_input::-webkit-inner-spin-button]:appearance-none [&_input]:[-moz-appearance:textfield]"
              :min="MIN_QUESTIONS"
              :max="MAX_QUESTIONS"
              :ui="{ base: 'text-center' }"
            />
            <UButton
              icon="i-lucide-plus"
              color="neutral"
              variant="soft"
              :disabled="formState.questionCount >= MAX_QUESTIONS"
              @click="incrementQuestions"
            />
          </div>
        </UFormField>

        <UFormField
          label="Keel"
          name="language"
        >
          <div class="flex gap-2">
            <UButton
              v-for="lang in languageOptions"
              :key="lang.value"
              :label="lang.value.toUpperCase()"
              :leading-icon="lang.icon"
              :variant="formState.language === lang.value ? 'outline' : 'soft'"
              :color="formState.language === lang.value ? 'primary' : 'neutral'"
              size="sm"
              @click="formState.language = lang.value"
            />
          </div>
        </UFormField>
      </div>

      <UFormField
        label="Keerukus"
        name="difficulty"
      >
        <div class="space-y-3">
          <div class="flex items-center justify-between text-xs">
            <span class="text-muted"> Lihtne </span>
            <UBadge
              :color="difficultyColor"
              variant="outline"
              size="lg"
            >
              {{ difficultyLabel }}
            </UBadge>
            <span class="text-muted"> Raske </span>
          </div>
          <USlider
            v-model="formState.difficulty"
            :min="0"
            :max="2"
            :step="1"
            :ui="{
              range: `bg-${difficultyColor}`,
              thumb: `ring-${difficultyColor}`
            }"
          />
        </div>
      </UFormField>

      <UFormField
        label="Loovus"
        name="creativity"
      >
        <div class="space-y-3">
          <div class="flex items-center justify-between text-xs">
            <span class="text-muted"> Täpne </span>
            <UBadge
              :color="creativityColor"
              variant="outline"
              size="lg"
            >
              {{ creativityLabel }}
            </UBadge>
            <span class="text-muted"> Loov </span>
          </div>
          <USlider
            v-model="formState.creativity"
            type="range"
            variant="neutral"
            :min="0"
            :max="1"
            :step="0.01"
            :ui="{ range: 'bg-neutral', thumb: `ring-${creativityColor}` }"
          />
        </div>
      </UFormField>

      <div class="flex justify-center pt-4">
        <UButton
          icon="i-lucide-wand-sparkles"
          @click="handleGenerate"
        >
          Genereeri
        </UButton>
      </div>
      <div class="flex justify-center -mt-4">
        <UButton
          variant="link"
          color="neutral"
          size="sm"
          @click="handleCreateEmpty"
        >
          Tahan alustada tühja küsimustikuga
        </UButton>
      </div>
    </template>
  </UCard>
</template>
