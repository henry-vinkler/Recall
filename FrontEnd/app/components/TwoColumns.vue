<script setup lang="ts">
import { twMerge } from 'tailwind-merge'

interface Props {
  ui?: {
    root?: string
    left?: string
    right?: string
  }
}

const props = withDefaults(defineProps<Props>(), {
  ui: () => ({})
})

const slots = useSlots()

const hasLeft = computed(() => !!slots.left)
const hasRight = computed(() => !!slots.right)
const hasBothSlots = computed(() => hasLeft.value && hasRight.value)
const hasOnlyOneSlot = computed(() => hasLeft.value !== hasRight.value)

const defaultClasses = {
  root: 'grid w-full gap-4',
  left: '',
  right: ''
}

const rootClasses = computed(() => {
  const baseClasses = hasBothSlots.value
    ? 'grid-cols-1 md:grid-cols-2'
    : 'grid-cols-1 place-items-center'

  return twMerge(defaultClasses.root, baseClasses, props.ui?.root)
})

const leftClasses = computed(() => {
  const baseClasses = hasOnlyOneSlot.value && hasLeft.value ? 'w-full max-w-2xl' : ''
  return twMerge(defaultClasses.left, baseClasses, props.ui?.left)
})

const rightClasses = computed(() => {
  const baseClasses = hasOnlyOneSlot.value && hasRight.value ? 'w-full max-w-2xl' : ''
  return twMerge(defaultClasses.right, baseClasses, props.ui?.right)
})
</script>

<template>
  <div :class="rootClasses">
    <div :class="leftClasses">
      <slot name="left" />
    </div>

    <div :class="rightClasses">
      <slot name="right" />
    </div>
  </div>
</template>
