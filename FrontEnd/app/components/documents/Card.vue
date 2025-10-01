<script setup lang="ts">
import type { Document } from '#imports'

interface Props {
  document: Document
  isFocused?: boolean
}

interface Emits {
  (
    event: 'document-select' | 'document-delete' | 'document-share',
    document: Document
  ): void
}

const props = withDefaults(defineProps<Props>(), {
  isFocused: false
})

const emit = defineEmits<Emits>()

const handleCardClick = () => {
  emit('document-select', props.document)
}

const handleDeleteClick = (event: Event) => {
  event.stopPropagation()
  emit('document-delete', props.document)
}

const handleShareClick = (event: Event) => {
  event.stopPropagation()
  emit('document-share', props.document)
}
</script>

<template>
  <UCard
    variant="subtle"
    :class="[
      isFocused ? 'ring-primary' : '',
      'hover:cursor-pointer hover:bg-default-500 transition-colors duration-200',
      'mb-2 m-0.5'
    ]"
    :ui="{ header: 'flex justify-between' }"
    @click="handleCardClick"
  >
    <template #header>
      <span>
        {{ document.title }}
        <div class="mt-1 text-sm font-normal text-default/70">Aadu 25/09/22</div>
      </span>
      <div class="flex gap-2 self-baseline">
        <span label="Delete" @click="handleDeleteClick">
          <UButton
            icon="i-lucide-trash-2"
            variant="ghost"
            color="neutral"
            size="md"
            class="rounded-full"
          />
        </span>
        <span label="Share" @click="handleShareClick">
          <UButton
            icon="i-lucide-share-2"
            variant="ghost"
            color="neutral"
            size="md"
            class="rounded-full"
          />
        </span>
      </div>
    </template>

    <!-- {{ document.title }} -->
  </UCard>
</template>
