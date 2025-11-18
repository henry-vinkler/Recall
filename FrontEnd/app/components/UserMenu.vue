<script setup lang="ts">
import type { DropdownMenuItem } from '@nuxt/ui'
import { useUserStore } from '@/stores/userStore'

const { username, userFullname } = useUserStore()

defineProps<{
  collapsed?: boolean
}>()

const user = ref({
  name: userFullname || username,
  avatar: {
    alt: userFullname || username,
    size: 'sm' as const
  }
})

const items = computed<DropdownMenuItem[][]>(() => [
  [
    {
      type: 'label',
      label: user.value.name,
      avatar: user.value.avatar,
      icon: 'i-lucide-user'
    },
    ...(UserRole.Admin
      ? [
          {
            type: 'label' as const,
            label: 'Role: Admin',
            class: 'text-dimmed'
          }
        ]
      : [])
  ],
  [
    {
      label: 'Log out',
      icon: 'i-lucide-log-out',
      onSelect: () => {
        useUserStore().logout()
      }
    }
  ]
])
</script>

<template>
  <UDropdownMenu
    :items="items"
    :content="{ align: 'center', collisionPadding: 12 }"
    :ui="{
      item: 'text-xl sm:text-sm',
      label: 'text-lg sm:text-sm text-muted',
      itemLeadingIcon: 'mr-2 size-6 sm:size-5',
      content: collapsed ? 'w-48' : 'w-(--reka-dropdown-menu-trigger-width)'
    }"
  >
    <UButton
      v-bind="{
        ...user,
        // label: collapsed ? undefined : user?.name,
        trailingIcon: collapsed ? undefined : 'i-lucide-chevrons-up-down'
      }"
      color="neutral"
      variant="ghost"
      block
      :square="collapsed"
      class="data-[state=open]:bg-elevated text-xl sm:text-sm"
      :ui="{
        leadingAvatar: 'size-8 sm:size-6 h-10 w-10 sm:h-8 sm:w-8',
        trailingIcon: 'text-dimmed'
      }"
    />
  </UDropdownMenu>
</template>
