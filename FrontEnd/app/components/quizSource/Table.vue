<script setup lang="ts">
import type { TableColumn, TableRow } from '@nuxt/ui'

interface FilterProps {
  filter?: string
  categories?: string
}

const props = defineProps<{
  filterProps: FilterProps
}>()

const { quizSources, isLoading } = storeToRefs(useQuizSourceStore())
const { trimText } = useTextTrimming()

const table = useTemplateRef('table')
const globalFilter = ref(props.filterProps.filter || '')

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
    header: 'Kategooria'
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

watch(
  () => props.filterProps.filter,
  newFilter => (globalFilter.value = newFilter || '')
)

watch(
  () => props.filterProps.categories,
  (newVal) => {
    if (!table?.value?.tableApi) return

    const statusColumn = table.value.tableApi.getColumn('category')
    if (!statusColumn) return

    if (newVal === 'Kõik') {
      statusColumn.setFilterValue(undefined)
    } else {
      statusColumn.setFilterValue(newVal)
    }
  }
)
</script>

<template>
  <UTable
    ref="table"
    v-model:global-filter="globalFilter"
    v-model:row-selection="rowSelection"
    :columns="columnItems"
    :rows="[]"
    :data="quizSources"
    class="h-full"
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
</template>
