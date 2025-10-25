<!-- pages/quizzes/[id].vue -->
<script setup lang="ts">
import { useDateFormat } from '@vueuse/core'
import { storeToRefs } from 'pinia'
import type { Quiz } from '~/types/Quiz'
import { useQuizStore } from '~/stores/quizStore'

const store = useQuizStore()
const { items, isLoaded } = storeToRefs(store)

const api = useApi()
const started = ref(false)
const sourceDescription = ref<string>('')

onMounted(async () => {
  if (!isLoaded.value) await store.getAll()
  await loadDescription()
})

const route = useRoute()
const id = computed(() => String(route.params.id))

const quiz = computed<Quiz | undefined>(() =>
  items.value.find(q => String(q.id) === id.value)
)

const createdAt = computed(() => {
  const d = quiz.value?.createdAt
  return d ? useDateFormat(new Date(String(d)), 'DD.MM.YYYY HH:mm').value : ''
})

async function loadDescription() {
  // ждём пока квиз появится в реактивности
  await nextTick()
  const q = quiz.value
  if (!q) return

  try {
    // минимальный тип, чтобы взять только kirjeldus
    type QuizSource = { description?: string }
    // эндпоинт может называться /quizsource или /quiz-source — в проекте обычно второй вариант.
    // если у вас другой, просто поменяй строку ниже.
    const res = await api.customFetch<QuizSource>(`/quiz-source/${q.quizSourceId}`)
    sourceDescription.value = res?.description ?? ''
  } catch {
    sourceDescription.value = ''
  }
}

function start() {
  started.value = true
}

function generate() {
  if (!quiz.value) return
  store.generateQuiz(String(quiz.value.quizSourceId))
}
</script>

<template>
  <UDashboardPanel :ui="{ body: 'sm:pt-0' }">
    <template #header>
      <UDashboardNavbar :title="quiz?.title || 'Küsimustikud'">
        <template #leading><UDashboardSidebarCollapse /></template>
        <template #right>
          <UButton
            to="/quizzes"
            size="sm"
            variant="ghost"
            color="neutral"
            icon="i-lucide-arrow-left"
            label="Tagasi"
            class="rounded-full"
          />
        </template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div v-if="quiz" class="space-y-4">
        <!-- Превью карточка: заголовок, дата, kirjeldus и Start -->
        <UCard variant="subtle">
          <template #header>
            <h3 class="font-medium">{{ quiz.title }}</h3>
            <div class="text-sm text-muted">{{ createdAt }}</div>
          </template>

          <div class="space-y-3">
            <p v-if="sourceDescription" class="text-default whitespace-pre-line">
              {{ sourceDescription }}
            </p>

            <div class="flex justify-end">
              <UButton size="sm" icon="i-lucide-play" @click="start">
                Start
              </UButton>
            </div>
          </div>
        </UCard>

        <!-- После старта показываем вопросы; если их нет — пустой стейт -->
        <UCard v-if="started" variant="subtle">
          <template v-if="quiz.questions?.length">
            <div
              v-for="(q, idx) in quiz.questions"
              :key="q.id"
              class="p-3 rounded border border-default/20"
            >
              <div class="font-medium">{{ idx + 1 }}. {{ q.text }}</div>
              <ul class="mt-2 list-disc pl-6">
                <li v-for="a in q.answers" :key="a.id">{{ a.text }}</li>
              </ul>
            </div>
          </template>

          <template v-else>
            <div class="h-72 flex flex-col items-center justify-center text-center gap-3">
              <UIcon name="i-lucide-brain-circuit" class="w-10 h-10 opacity-60 -scale-x-100" />
              <div class="text-sm text-muted">Küsimused puuduvad</div>
              <UButton size="sm" icon="i-lucide-sparkles" @click="generate">
                Genereeri küsimused
              </UButton>
            </div>
          </template>
        </UCard>
      </div>

      <UAlert
        v-else
        color="warning"
        title="Ei leitud"
        description="Sellist kviiži ei ole olemas või see on eemaldatud."
        class="my-8"
      />
    </template>
  </UDashboardPanel>
</template>

