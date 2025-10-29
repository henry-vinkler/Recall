<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'

const store = useQuizStore()
const { quizzes, currentQuiz } = storeToRefs(store)
const { getQuizById } = store

onMounted(async () => {
  if (quizzes.value.length === 0) await store.getAllQuizzes()
})

async function selectQuiz(qId: string) {
  await getQuizById(qId)
}
</script>

<template>
  <UDashboardPanel id="quizzes">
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
      <div class="grid grid-cols-1 md:grid-cols-2 md:gap-4 md:min-h-full">
        <div class="flex flex-col h-full p-2 pt-0 mb-6 sm:mb-12 overflow-y-auto">
          <div class="space-y-3">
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
                  @click="selectQuiz(String(quiz.id))"
                >
                  <template #body>
                    <h3>
                      {{ quiz.title }}
                    </h3>
                    <div class="space-x-2 text-sm text-muted">
                      <span>
                        {{ new Date(quiz.createdAt!).toLocaleDateString() }}
                      </span>
                      <span>Küsimuste arv: {{ quiz.questions?.length || 0 }}</span>
                    </div>
                  </template>
                </UPageCard>
              </UPageList>
            </template>
          </div>
        </div>

        <div class="h-full mt-1 p-2 pt-0">
          <!-- No Quiz Selected -->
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
          <UPageCard
            v-if="currentQuiz"
            variant="soft"
            class=""
            :ui="{ body: 'h-full mb-4' }"
          >
            <template #header>
              <h3 class="font-bold">{{ currentQuiz.title }}</h3>
            </template>
            <template #body>
              <div class="text-sm text-muted mb-1">Kirjeldus</div>
              <p class="">Kirjeldus puudub</p>
              <div class="text-sm text-muted mb-1">Küsimused</div>
              <div
                v-for="(question, index) in currentQuiz.questions"
                :key="question.id"
              >
                <span class="text-sm font-medium">{{ index + 1 }}. </span>
                <span>{{ question.text }}</span>
              </div>
            </template>
            <template #footer>
              <UButton
                label=" Alusta"
                color="primary"
                icon="i-lucide-play"
                @click="navigateTo(`/quiz-attempt/${currentQuiz.id}`)"
              />
            </template>
          </UPageCard>
        </div>
      </div>
    </template>
  </UDashboardPanel>
</template>
