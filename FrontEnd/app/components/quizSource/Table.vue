<script setup lang="ts">
import type { TableColumn, TableRow } from '@nuxt/ui'
import useFormatting from '~/composables/useFormatting'

const { trimText } = useFormatting()

const { quizSources } = storeToRefs(useQuizSourceStore())

const columnItems: TableColumn<QuizSource>[] = [
  {
    accessorKey: 'id',
    header: 'ID',
    cell: ({ row }) => h('p', { class: 'text-muted' }, row.index + 1)
  },
  {
    accessorKey: 'title',
    header: 'Pealkiri',
    cell: ({ row }) =>
      h('p', { class: 'font-medium text-highlighted' }, row.original.title)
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

const rowSelection = ref<Record<string, boolean>>({})

async function onSelect(row: TableRow<QuizSource>) {
  // row.toggleSelected(!row.getIsSelected())
  await navigateTo('/quiz-sources/' + row.original.slug)
}
</script>

<template>
  <UTable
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
    @select="onSelect"
  />
</template>
