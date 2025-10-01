<script setup lang="ts">
import type { Document } from '#imports'
import type { TableColumn, TableRow } from '@nuxt/ui'

const { documents } = storeToRefs(useDocumentStore())
const columnItems: TableColumn<Document>[] = [
  {
    accessorKey: 'id',
    header: 'ID'
  },
  {
    accessorKey: 'title',
    header: 'Pealkiri',
    cell: ({ row }) => {
      return h('p', { class: 'font-medium text-highlighted' }, row.original.title)
    }
  },
  {
    accessorKey: 'category',
    header: 'Kategooria'
  },
  {
    accessorKey: 'content',
    header: 'Sisu',
    cell: ({ row }) =>
      row.original.content.slice(0, 50) + (row.original.content.length > 50 ? '...' : '')
  },
  {
    accessorKey: 'createdAt',
    header: 'Kuupäev',
    cell: ({ row }) => new Date(row.original.createdAt).toLocaleDateString()
  }
]

const table = useTemplateRef('table')

const rowSelection = ref<Record<string, boolean>>({})

async function onSelect(row: TableRow<Document>) {
  // row.toggleSelected(!row.getIsSelected())
  await navigateTo('/documents/' + row.original.id)
}
</script>

<template>
  <UTable
    ref="table"
    v-model:row-selection="rowSelection"
    :columns="columnItems"
    :rows="[]"
    :data="documents"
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
