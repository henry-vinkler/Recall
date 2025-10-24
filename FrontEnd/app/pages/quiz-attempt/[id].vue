<script setup lang="ts">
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
  <UPage class="mx-auto max-w-3xl px-4 sm:px-6">
    <UPageHeader
      :ui="{
        container: 'grid grid-cols-1 justify-items-center gap-y-1',
        title: 'text-base md:text-xl font-semibold',
        description: 'w-full max-w-3xl'
      }"
      :title="quiz.quiz?.title ?? 'Küsimustik'"
    >
      <template #description>
        <div class="w-full space-y-1">
          <UProgress
            :model-value="quiz.index + 1"
            :max="quiz.questions.length || 1"
            size="md"
          />
          <div class="text-center text-xs md:text-sm text-neutral-500">
            Progress: {{ quiz.progressLabel }}
          </div>
        </div>
      </template>
    </UPageHeader>

    <UPageBody>
      <!-- Loading -->
      <div v-if="quiz.loading" class="max-w-3xl mx-auto">
        <UPageCard variant="soft">
          <template #body>
            <p>Laen küsimusi…</p>
          </template>
        </UPageCard>
      </div>

      <!-- Error -->
      <div v-else-if="quiz.error" class="max-w-3xl mx-auto">
        <UPageCard variant="soft">
          <template #body>
            <p class="text-red-500">Viga: {{ quiz.error }}</p>
          </template>
        </UPageCard>
      </div>

      <!-- No quiz selected (no id in route) -->
      <div v-else-if="!quiz.quiz" class="max-w-3xl mx-auto">
        <UPageCard variant="soft">
          <template #body>
            <p>Palun ava küsimustik sobiva lingi kaudu (puudub <code>quizId</code>).</p>
          </template>
        </UPageCard>
      </div>

      <!-- Content -->
      <template v-else>
        <div v-if="quiz.current" class="max-w-3xl mx-auto space-y-6">
          <!-- Question card -->
          <UPageCard
            variant="soft"
            class="rounded-2xl border border-white/10 hover:border-white/20 transition-colors"
          >
            <template #body>
              <div class="flex items-start gap-4">
                <UAvatar :text="String(quiz.index + 1)" size="lg" class="shrink-0" />
                <p class="text-lg leading-relaxed font-medium">
                  {{ quiz.current.text }}
                </p>
              </div>
            </template>
          </UPageCard>

          <!-- Answers -->
          <UPageList class="space-y-2">
            <UPageCard
              v-for="(opt, i) in quiz.current.answers"
              :key="opt.id"
              variant="soft"
              class="cursor-pointer rounded-2xl border border-white/10 hover:border-white/20 transition-colors"
              :highlight="quiz.selectedId === opt.id || (quiz.submitted && quiz.selectedId === opt.id)"
              :highlight-color="quiz.highlightColor(opt.id!)"
              @click="quiz.selectAnswer(opt.id!)"
            >
              <template #body>
                <div class="flex items-start gap-4">
                  <UAvatar :text="quiz.labelFor(i)" />
                  <p class="leading-relaxed">
                    {{ opt.text }}
                  </p>
                </div>
              </template>
            </UPageCard>
          </UPageList>

          <!-- Submit / Next -->
          <div class="pt-4">
            <UButton
              size="xl"
              block
              :color="!quiz.submitted ? 'primary' : 'success'"
              :disabled="(!quiz.submitted && !quiz.canSubmit) || (quiz.submitted && !quiz.canGoNext)"
              @click="quiz.submitOrNext"
            >
              {{ quiz.primaryLabel }}
            </UButton>
          </div>
        </div>
      </template>
    </UPageBody>
  </UPage>
</template>
