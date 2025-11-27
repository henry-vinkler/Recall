<script setup lang="ts">
import type { TableColumn, TableRow } from '@nuxt/ui'

const { quizSources, isLoading, categories } = storeToRefs(useQuizSourceStore())
const { trimText } = useTextTrimming()

const table = useTemplateRef('table')
const filter = ref('')
const selectedCategories = ref('')
const rowSelection = ref<Record<string, boolean>>({})

const columnItems: TableColumn<QuizSource>[] = [
  {
    accessorKey: 'id',
    header: 'ID',
    cell: ({ row }) => h('span', { class: 'text-muted' }, row.index + 1)
  },
  {
    accessorKey: 'title',
    header: 'Pealkiri',
    cell: ({ row }) =>
      h('span', { class: 'font-medium text-highlighted' }, row.original.title)
  },
  {
    accessorKey: 'description',
    header: 'Kirjeldus',
    cell: ({ row }) => trimText(row.original.description, 50)
  },
  {
    accessorKey: 'category',
    header: 'Kategooria',
    cell: ({ row }) => trimText(row.original.category, 20)
  },
  {
    accessorKey: 'createdAt',
    header: 'Kuupäev',
    cell: ({ row }) => new Date(row.original.createdAt).toLocaleDateString()
  }
]

async function onSelect(row: TableRow<QuizSource>) {
  // row.toggleSelected(!row.getIsSelected())
  await navigateTo('/quiz-sources/' + row.original.slug)
}

async function onSelectMobile(quizSource: QuizSource) {
  await navigateTo('/quiz-sources/' + quizSource.slug)
}

const filteredQuizSources = computed(() => {
  let filtered = quizSources.value

  if (selectedCategories.value) {
    filtered = filtered.filter(source => source.category === selectedCategories.value)
  }

  if (filter.value) {
    const searchLower = filter.value.toLowerCase()
    filtered = filtered.filter(
      source =>
        source.title.toLowerCase().includes(searchLower) ||
        source.description?.toLowerCase().includes(searchLower) ||
        source.category.toLowerCase().includes(searchLower)
    )
  }

  return filtered
})

watch(
  () => selectedCategories.value,
  newVal => {
    if (!table?.value?.tableApi) return

    const categoryColumn = table.value.tableApi.getColumn('category')
    if (!categoryColumn) return
    categoryColumn.setFilterValue(newVal)
  }
)
</script>

<template>
  <div class="flex flex-wrap sm:flex-nowrap px-0 gap-4">
    <UFieldGroup class="flex sm:w-53 w-full">
      <UButton
        v-if="selectedCategories"
        icon="i-lucide-x"
        color="neutral"
        variant="outline"
        :padded="false"
        @click="selectedCategories = ''"
      />
      <USelectMenu
        v-model="selectedCategories"
        placeholder="Kategooria"
        :items="categories"
        class="flex-1"
      />
    </UFieldGroup>

    <UInput
      v-model="filter"
      variant="outline"
      placeholder="Filter..."
      class="sm:w-53 w-full"
    >
      <template #trailing>
        <UButton
          v-if="filter"
          icon="i-lucide-x"
          color="neutral"
          variant="link"
          :padded="false"
          @click="filter = ''"
        />
      </template>
    </UInput>
  </div>

  <!-- Desktop Table View -->
  <UTable
    ref="table"
    v-model:global-filter="filter"
    v-model:row-selection="rowSelection"
    :columns="columnItems"
    :data="quizSources"
    class="hidden sm:block h-full"
    :ui="{
      base: 'table-fixed border-separate border-spacing-0',
      thead: '[&>tr]:bg-elevated/50 [&>tr]:after:content-none',
      tbody:
        '[&>tr]:last:[&>td]:border-b-0 [&>tr]:hover:bg-info/10 [&>tr]:hover:cursor-pointer',
      th: 'py-2 first:rounded-l-lg last:rounded-r-lg border-y border-default first:border-l last:border-r',
      td: 'border-b border-default'
    }"
    sticky="header"
    :loading="isLoading"
    @select="onSelect"
  />

  <!-- Mobile List View -->
  <UPageList
    v-if="!isLoading"
    class="block sm:hidden"
    divide
  >
    <UPageCard
      v-for="quizSource in filteredQuizSources"
      :key="quizSource.id"
      :title="quizSource.title"
      :description="quizSource.description"
      variant="ghost"
      @click="onSelectMobile(quizSource)"
    >
      <template #default>
        <div class="flex items-center justify-between w-full gap-3">
          <span class="text-xs text-muted">
            {{ new Date(quizSource.createdAt).toLocaleDateString() }}
          </span>
          <UBadge
            color="neutral"
            variant="subtle"
          >
            {{ quizSource.category }}
          </UBadge>
        </div>
      </template>
    </UPageCard>
  </UPageList>

  <!-- Mobile Loading State -->
  <div
    v-if="isLoading"
    class="block sm:hidden space-y-4"
  >
    <USkeleton
      v-for="i in 5"
      :key="i"
      class="h-20 w-full"
    />
  </div>
</template>
