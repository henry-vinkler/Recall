<script setup lang="ts"></script>

<template>
  <UDashboardPanel id="home">
    <template #header>
      <UDashboardNavbar title="Home" :ui="{ right: 'gap-3' }">
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <!-- <QuizSourceAddModal /> -->
          <DashboardHeaderButtonGroup />
        </template>
      </UDashboardNavbar>

      <UDashboardToolbar>
        <template #left>
          UDashboardToolbar #left
          <!-- NOTE: The `-ms-1` class is used to align with the `DashboardSidebarCollapse` button here. -->
        </template>
      </UDashboardToolbar>
    </template>

    <template #body>
      <QuizSourceTable />
    </template>
  </UDashboardPanel>
</template>
