<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useQuizStore } from '~/stores/quizStore'
import type { DropdownMenuItem } from '@nuxt/ui'
import type { Group, GroupQuiz } from '~/types/Group'

const quizStore = useQuizStore()
const { quizzes } = storeToRefs(quizStore)

const isSourceModalOpen = ref(false)
const isGroupModalOpen = ref(false)

const dropdownItems: DropdownMenuItem[][] = [
  [
    {
      label: 'Allikas',
      icon: 'i-lucide-book-open',
      onSelect: () => (isSourceModalOpen.value = true)
    },
    {
      label: 'Grupp',
      icon: 'i-lucide-users',
      onSelect: () => (isGroupModalOpen.value = true)
    }
  ]
]

const mockGroupData: Group[] = [
  {
    id: 'g1',
    name: 'Grupp 1 - Matemaatika',
    category: 'Matemaatika',
    members: [
      { id: 1, name: 'Aadu Metsataga' },
      { id: 2, name: 'Mari Õpilane' },
      { id: 3, name: 'Jüri K.' },
      { id: 4, name: 'Kati L.' },
      { id: 5, name: 'Marek M.' },
      { id: 6, name: 'Anna Õ.' },
      { id: 7, name: 'Karl T.' },
      { id: 8, name: 'Liis P.' }
    ],
    quizzes: []
  },
  {
    id: 'g2',
    name: 'Grupp 2 - Ajalugu',
    category: 'Ajalugu',
    members: [
      { id: 9, name: 'Aadu Metsataga' },
      { id: 10, name: 'Helena H.' },
      { id: 11, name: 'Markus R.' },
      { id: 12, name: 'Triin S.' },
      { id: 13, name: 'Olga V.' },
      { id: 14, name: 'Andres P.' }
    ],
    quizzes: []
  }
]

const groups = computed<Group[]>(() => {
  return mockGroupData.map(group => ({
    ...group,
    quizzes: quizzes.value
      .filter(q => q.category?.toLowerCase() === group.category.toLowerCase())
      .map(q => ({
        id: q.id,
        title: q.title
      }))
  }))
})

const searchQuery = ref('')
const selectedGroupId = ref<string | number | null>(null)

const filteredGroups = computed(() => {
  if (!searchQuery.value) return groups.value

  const query = searchQuery.value.toLowerCase()
  return groups.value.filter(g => g.name.toLowerCase().includes(query))
})

const selectedGroup = computed(
  () => groups.value.find(g => g.id === selectedGroupId.value) ?? null
)

function selectGroup(id: string | number) {
  selectedGroupId.value = id
}

function openQuiz(quizId: string | number) {
  navigateTo(`/quizzes/${quizId}`)
}
</script>

<template>
  <UDashboardPanel
    id="groups"
    :ui="{ body: 'sm:py-0' }"
  >
    <!-- HEADER -->
    <template #header>
      <UDashboardNavbar
        title="Rühmad"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading><UDashboardSidebarCollapse /></template>

        <template #right>
          <DashboardHeaderButtonGroup :items="dropdownItems" />

          <QuizSourceAddModal v-model:open="isSourceModalOpen" />
          <GroupAddModal v-model:open="isGroupModalOpen" />
        </template>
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

    <!-- BODY -->
    <template #body>
      <TwoColumns
        :ui="{
          root: 'min-h-full',
          left: 'h-full overflow-y-auto py-4',
          right: 'hidden md:block h-full py-4 overflow-y-auto pr-4'
        }"
      >
        <template #left>
          <UCard
            v-if="!groups.length"
            variant="soft"
            :ui="{
              root: 'flex flex-col items-center h-full',
              body: 'flex flex-1 flex-col items-center justify-center text-center gap-3'
            }"
          >
            <UIcon
              name="i-lucide-users"
              class="w-10 h-10 opacity-60"
            />
            <p class="text-sm text-muted">Ühtegi rühma ei ole saadaval</p>
          </UCard>

          <UCard
            v-else-if="searchQuery && !filteredGroups.length"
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
              Otsingule "{{ searchQuery }}" ei leitud ühtegi rühma.
            </p>
          </UCard>

          <template v-else>
            <UPageList
              :items="filteredGroups"
              class="grid grid-cols-1 gap-2 md:gap-3 mx-0.5"
            >
              <UPageCard
                v-for="group in filteredGroups"
                :key="group.id"
                variant="soft"
                :highlight="group.id === selectedGroupId"
                :ui="{
                  container: 'sm:px-6 sm:py-4',
                  header: 'mb-1 font-medium',
                  footer: 'flex space-x-2 pt-0 text-muted'
                }"
                @click="selectGroup(group.id)"
              >
                <template #header>
                  {{ group.name }}
                </template>

                <template #footer>
                  <UBadge
                    variant="outline"
                    color="neutral"
                  >
                    {{ group.members.length }} liiget
                  </UBadge>
                  <UBadge
                    variant="outline"
                    color="info"
                  >
                    {{ group.quizzes.length }} küsimustikku
                  </UBadge>
                </template>
              </UPageCard>
            </UPageList>
          </template>
        </template>

        <template #right>
          <div class="flex h-full justify-center md:justify-end">
            <div class="w-full md:max-w-xl">
              <UPageCard
                v-if="!selectedGroup"
                variant="soft"
                class="flex flex-col items-center h-full py-8"
                :ui="{
                  body: 'flex flex-col items-center gap-2 justify-center '
                }"
              >
                <template #body>
                  <RecallLogo size="size-10" />
                  <h3 class="font-medium text-muted">Vali rühm</h3>
                </template>
              </UPageCard>

              <UPageCard
                v-else
                variant="soft"
                class="mt-0"
              >
                <template #header>
                  <div class="flex items-center justify-between gap-4">
                    <h2 class="font-semibold">
                      {{ selectedGroup.name }}
                    </h2>
                    <div class="text-xs text-muted flex gap-2">
                      <span>{{ selectedGroup.members.length }} liiget</span>
                      <span>•</span>
                      <span>{{ selectedGroup.quizzes.length }} küsimustikku</span>
                    </div>
                  </div>
                </template>

                <template #body>
                  <div class="space-y-4 text-sm">
                    <div>
                      <p class="text-xs text-muted mb-1">
                        Liikmed ({{ selectedGroup.members.length }})
                      </p>

                      <template v-if="selectedGroup.members.length">
                        <div class="grid grid-cols-1 sm:grid-cols-2 gap-y-1 gap-x-6">
                          <div
                            v-for="member in selectedGroup.members.slice(0, 8)"
                            :key="member.id"
                            class="flex items-center gap-2"
                          >
                            <span class="h-1.5 w-1.5 rounded-full bg-muted" />
                            <span>{{ member.name }}</span>
                          </div>
                        </div>

                        <p
                          v-if="selectedGroup.members.length > 8"
                          class="mt-1 text-xs text-muted"
                        >
                          ja veel {{ selectedGroup.members.length - 8 }} liiget
                        </p>
                      </template>

                      <p
                        v-else
                        class="mt-1 text-sm text-muted"
                      >
                        Liikmeid ei ole
                      </p>
                    </div>

                    <div>
                      <p class="text-xs text-muted mb-1">Küsimustikud</p>

                      <template v-if="selectedGroup.quizzes.length">
                        <ol class="space-y-1">
                          <li
                            v-for="(quiz, index) in selectedGroup.quizzes"
                            :key="quiz.id"
                            class="flex gap-2 cursor-pointer hover:text-primary transition-colors"
                            @click="openQuiz(quiz.id)"
                          >
                            <span class="text-muted min-w-[1.5rem] text-right">
                              {{ index + 1 }}.
                            </span>
                            <span>{{ quiz.title }}</span>
                          </li>
                        </ol>
                      </template>

                      <p
                        v-else
                        class="mt-1 text-sm text-muted"
                      >
                        Küsimustikke ei ole
                      </p>
                    </div>
                  </div>
                </template>
              </UPageCard>
            </div>
          </div>
        </template>
      </TwoColumns>
    </template>
  </UDashboardPanel>
</template>
