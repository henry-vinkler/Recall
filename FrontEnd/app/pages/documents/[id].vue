<script setup lang="ts">
const { document } = storeToRefs(useDocumentStore())
</script>

<template>
  <UDashboardPanel id="Õppematerjalid">
    <template #header>
      <UDashboardNavbar title="Õppematerjalid" :ui="{ right: 'gap-3' }">
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <DocumentsAddModal />
          <DashboardHeaderButtonGroup />
        </template>
      </UDashboardNavbar>
    </template>

    <template #body>
      <div class="grid grid-cols-2 gap-4 h-full">
        <div class="p-2 rounded flex flex-col h-full">
          {{ $route.params.id }}
          <h1>{{ document?.title }}</h1>
          <p>{{ document?.category }}</p>
          <p>{{ document?.content }}</p>
          <p>{{ document?.createdAt }}</p>
        </div>
        <div class="p-2 rounded">Right column content</div>
      </div>
    </template>
  </UDashboardPanel>
</template>
