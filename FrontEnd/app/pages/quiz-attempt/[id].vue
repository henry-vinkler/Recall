<script setup lang="ts">
import type { container } from '#build/ui'
import { useQuizSessionsStore } from '~/stores/quizSessionsStore'

const quiz = useQuizSessionsStore()
const route = useRoute()

onMounted(() => {
  const id = String(route.params.id ?? route.query.quizId ?? '')
  if (id) {
    quiz.loadByQuizId(id)
  }
})
</script>

<template>
  <UDashboardPanel
    id="Küsimustik"
    :ui="{ body: 'items-center justify-center' }"
  >
    <template #header>
      <UDashboardNavbar
        :title="quiz.quiz?.title ?? 'Küsimustik'"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <!-- <DashboardHeaderButtonGroup /> -->
        </template>
      </UDashboardNavbar>

      <UDashboardToolbar :ui="{ root: 'border-none min-h-fit' }">
        <div class="w-full">
          <UProgress
            :model-value="quiz.index"
            :max="quiz.questions.length || 1"
            size="sm"
            :ui="{ status: 'self-end' }"
          />
          <div class="flex flex-row-reverse text-xs md:text-sm">
            {{ quiz.progressLabel }}
          </div>
        </div>
      </UDashboardToolbar>
    </template>

    <template #body>
      <div class="w-full md:w-1/2 xl:w-1/3 2xl:w-1/4 overflow-auto">
        <template v-if="quiz.current">
          <!-- Question card -->
          <UCard
            variant="outline"
            :ui="{
              root: '',
              header: 'flex items-baseline gap-4',
              body: 'py-6 pb-12 md:py-8 md:pb-16',
              footer: ''
            }"
          >
            <template #header>
              <UAvatar
                :text="String(quiz.index + 1)"
                size="lg"
              />
              <p class="text-lg font-medium">
                {{ quiz.current.text }}
              </p>
            </template>

            <!-- Answers -->
            <UPageList class="gap-3">
              <UPageCard
                v-for="(opt, i) in quiz.current.answers"
                :key="opt.id"
                variant="soft"
                :ui="{ body: 'flex items-center gap-4' }"
                class="cursor-pointer"
                :highlight="
                  quiz.selectedId === opt.id
                    || (quiz.submitted && quiz.selectedId === opt.id)
                "
                :highlight-color="quiz.highlightColor(opt.id!)"
                @click="quiz.selectAnswer(opt.id!)"
              >
                <template #body>
                  <UAvatar :text="quiz.labelFor(i)" />
                  <span>
                    {{ opt.text }}
                  </span>
                </template>
              </UPageCard>
            </UPageList>

            <!-- Submit / Next -->
            <template #footer>
              <UButton
                size="xl"
                block
                :color="quiz.submitted ? 'success' : 'primary'"
                :disabled="
                  (!quiz.submitted && !quiz.canSubmit)
                    || (quiz.submitted && !quiz.canGoNext)
                "
                @click="quiz.submitOrNext"
              >
                {{ quiz.primaryLabel }}
              </UButton>
            </template>
          </UCard>
        </template>
      </div>
    </template>
  </UDashboardPanel>
</template>
