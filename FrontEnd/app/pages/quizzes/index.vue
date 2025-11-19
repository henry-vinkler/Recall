<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'

const sessions = useQuizSessionsStore()
const store = useQuizStore()
const { quizzes, currentQuiz } = storeToRefs(store)
const { getQuizById } = store

const { isMobile } = useResponsive()

const searchQuery = ref('')

const filteredQuizzes = computed(() => {
  if (!searchQuery.value) return quizzes.value

  const query = searchQuery.value.toLowerCase()
  return quizzes.value.filter(quiz => quiz.title.toLowerCase().includes(query))
})

onMounted(async () => {
  if (quizzes.value.length === 0) await store.getAllQuizzes()
})

onUnmounted(() => {
  store.clearCurrentQuiz()
})

async function selectQuiz(qId: string) {
  if (isMobile.value) {
    await navigateTo(`/quizzes/${qId}`)
  } else {
    await getQuizById(qId)
  }
}

async function startQuizAttempt() {
  if (currentQuiz.value) {
    await sessions.startSession(currentQuiz.value.id)
    navigateTo(`/quiz-attempt/${currentQuiz.value.id}`)
  }
}
</script>

<template>
  <UDashboardPanel
    id="quizzes"
    :ui="{ body: 'sm:py-0' }"
  >
    <template #header>
      <UDashboardNavbar
        title="Küsimustikud"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading><UDashboardSidebarCollapse /></template>
      </UDashboardNavbar>

      <UDashboardToolbar
        :ui="{
          root: 'pt-5 pb-1 border-none',
          left: 'w-full'
        }"
      >
        <template #left>
          <UInput
            v-model="searchQuery"
            placeholder="Otsi..."
            variant="outline"
            class="w-full sm:w-53"
          >
            <template #trailing>
              <UButton
                v-if="searchQuery"
                icon="i-lucide-x"
                color="neutral"
                variant="link"
                :padded="false"
                @click="searchQuery = ''"
              />
            </template>
          </UInput>
        </template>
      </UDashboardToolbar>
    </template>

    <template #body>
      <TwoColumns
        :ui="{
          root: 'min-h-full',
          left: 'h-full overflow-y-auto py-4',
          right: 'hidden md:block h-full py-4 overflow-y-auto'
        }"
      >
        <template #left>
          <UCard
            v-if="!quizzes.length"
            variant="soft"
            :ui="{
              root: 'flex flex-col items-center h-full',
              body: 'flex flex-1 flex-col items-center justify-center text-center gap-3'
            }"
          >
            <UIcon
              name="i-lucide-brain-circuit"
              class="w-10 h-10 opacity-60 -scale-x-100"
            />
            <p class="text-sm text-muted">Ühtegi küsimustikku ei ole saadaval</p>
            <QuizSourceAddModal />
          </UCard>

          <UCard
            v-else-if="searchQuery && !filteredQuizzes.length"
            variant="soft"
            :ui="{
              root: 'flex flex-col items-center h-full',
              body: 'flex flex-1 flex-col items-center justify-center text-center gap-3'
            }"
          >
            <UIcon
              name="i-lucide-search-x"
              class="w-10 h-10 opacity-60"
            />
            <p class="text-sm text-muted">
              Otsingule "{{ searchQuery }}" ei leitud ühtegi küsimustikku.
            </p>
          </UCard>

          <template v-else>
            <UPageList
              :items="filteredQuizzes"
              class="grid grid-cols-1 gap-2 md:gap-3 mx-0.5"
            >
              <UPageCard
                v-for="quiz in filteredQuizzes"
                :key="quiz.id"
                variant="soft"
                :highlight="quiz.id === currentQuiz?.id"
                :ui="{
                  container: 'sm:px-6 sm:py-4',
                  header: 'mb-1 font-medium',
                  footer: 'flex space-x-2 pt-0 text-muted'
                }"
                @click="selectQuiz(String(quiz.id))"
              >
                <template #header>
                  {{ quiz.title }}
                </template>

                <template #footer>
                  <UBadge
                    v-if="quiz.category"
                    variant="outline"
                    color="info"
                  >
                    {{ quiz.category }}
                  </UBadge>

                  <UBadge
                    variant="outline"
                    color="neutral"
                  >
                    {{ quiz.questions?.length || 0 }}
                  </UBadge>
                </template>
              </UPageCard>
            </UPageList>
          </template>
        </template>

        <template #right>
          <UPageCard
            v-if="!currentQuiz"
            variant="soft"
            class="flex flex-col items-center h-full py-8"
            :ui="{
              body: 'flex flex-col items-center gap-2 justify-center '
            }"
          >
            <template #body>
              <RecallLogo size="size-10" />
              <h3 class="font-medium text-muted">Vali küsimustik</h3>
            </template>
          </UPageCard>

          <!-- Quiz Selected -->
          <QuizDetailCard
            :quiz="currentQuiz"
            @start-quiz-attempt="startQuizAttempt"
          />
        </template>
      </TwoColumns>
    </template>
  </UDashboardPanel>
</template>
