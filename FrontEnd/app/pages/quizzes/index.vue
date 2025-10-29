<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'

const store = useQuizStore()
const { quizzes } = storeToRefs(store)

onMounted(async () => {
  if (quizzes.value.length === 0) await store.getAllQuizzes()
})

function open(qId: string) {
  navigateTo(`/quizzes/${qId}`)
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
    </template>

    <template #body>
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
          <UCard
            v-for="q in quizzes"
            :key="q.id"
            variant="soft"
            class="w-full"
            :ui="{ header: 'flex items-center justify-between' }"
            @click="open(String(q.id))"
          >
            <template #header>
              <div>
                <h3 class="font-medium text-highlight">{{ q.title }}</h3>
                <div class="text-sm text-muted">
                  Küsimuste arv: {{ q.questions?.length || 0 }}
                </div>
              </div>
              <UButton
                size="sm"
                variant="ghost"
                icon="i-lucide-chevron-right"
              >
                Vaata
              </UButton>
            </template>
          </UCard>
        </template>
      </div>
    </template>
  </UDashboardPanel>
</template>
