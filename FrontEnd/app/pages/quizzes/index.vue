<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'

const store = useQuizStore()
const { quizzes, currentQuiz } = storeToRefs(store)
const { getQuizById } = store

const isMobile = ref(false)
let resizeTimeout: ReturnType<typeof setTimeout>

onMounted(async () => {
  if (quizzes.value.length === 0) await store.getAllQuizzes()

  checkMobile()
  window.addEventListener('resize', handleResize)
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
})

function handleResize() {
  clearTimeout(resizeTimeout)
  resizeTimeout = setTimeout(checkMobile, 200)
}

function checkMobile() {
  isMobile.value = window.innerWidth < 768
}

async function selectQuiz(qId: string) {
  if (isMobile.value) {
    await navigateTo(`/quizzes/${qId}`)
  } else {
    await getQuizById(qId)
  }
}

function startQuiz() {
  if (currentQuiz.value?.id) {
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

      <UDashboardToolbar>
        <template #left> Filtering and sorting options can go here </template>
      </UDashboardToolbar>
    </template>

    <template #body>
      <TwoColumns
        :ui="{
          root: 'py-6',
          left: '',
          right: 'hidden md:block h-full mt-1 p-1 pt-0'
        }"
      >
        <template #left>
          <UCard
            v-if="!quizzes.length"
            variant="subtle"
            :ui="{
              body: 'h-72 flex flex-col items-center justify-center text-center gap-3'
            }"
          >
            <UIcon
              name="i-lucide-brain-circuit"
              class="w-10 h-10 opacity-60 -scale-x-100"
            />
            <p class="text-sm text-muted">
              Ühtegi küsimustikku ei ole saadaval. Loo uus küsimustik.
            </p>
          </UCard>

          <template v-else>
            <UPageList
              :items="quizzes"
              class="grid grid-cols-1 gap-2 md:gap-3 mt-1"
            >
              <UPageCard
                v-for="quiz in quizzes"
                :key="quiz.id"
                variant="soft"
                :highlight="quiz.id === currentQuiz?.id"
                :ui="{
                  container: 'md:p-6',
                  header: 'mb-2 font-medium',
                  footer: 'flex space-x-2 pt-0 text-muted'
                }"
                @click="selectQuiz(String(quiz.id))"
              >
                <template #header>
                  {{ quiz.title }}
                </template>

                <template #footer>
                  <UBadge
                    variant="outline"
                    color="neutral"
                  >
                    Kategooria nimi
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
            variant="outline"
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
            @start-quiz-attempt="startQuiz"
          />
        </template>
      </TwoColumns>
    </template>
  </UDashboardPanel>
</template>
