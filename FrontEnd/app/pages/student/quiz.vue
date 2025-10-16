<script setup lang="ts">
import { useStudentQuizStore } from '~/stores/studentQuizStore'

const quiz = useStudentQuizStore()
const route = useRoute()

const default_source_id = '11111111-1111-1111-1111-111111111111'

onMounted(() => {
  const sourceId = String(route.query.sourceId ?? default_source_id)
  if (sourceId) {
    quiz.loadByQuizSourceId(sourceId)
  }
})
</script>

<template>
  <UPage class="mx-auto max-w-3xl px-4 sm:px-6">
    <UPageHeader
      :ui="{
        container: 'grid grid-cols-1 justify-items-center gap-y-1',
        title: 'text-base md:text-xl font-semibold',
        description: 'text-xs md:text-sm text-neutral-500'
      }"
      :title="quiz.quiz?.title ?? 'Küsimustik'"
      :description="`Progress: ${quiz.progressLabel}`"
    />

    <UPageBody>
      <div v-if="quiz.loading" class="max-w-3xl mx-auto">
        <UPageCard variant="soft">
          <template #body>
            <p>Laen küsimusi…</p>
          </template>
        </UPageCard>
      </div>

      <div v-else-if="quiz.error" class="max-w-3xl mx-auto">
        <UPageCard variant="soft">
          <template #body>
            <p class="text-red-500">Viga: {{ quiz.error }}</p>
          </template>
        </UPageCard>
      </div>

      <div v-else class="max-w-3xl mx-auto space-y-6" v-if="quiz.current">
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
    </UPageBody>
  </UPage>
</template>
