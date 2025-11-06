<script setup lang="ts"></script>

<template>
  <UDashboardPanel id="home">
    <template #header>
      <UDashboardNavbar
        title="Home"
        :ui="{ right: 'gap-3' }"
      >
        <template #leading>
          <UDashboardSidebarCollapse />
        </template>

        <template #right>
          <QuizSourceAddModal />
          <!-- <DashboardHeaderButtonGroup /> -->
        </template>
      </UDashboardNavbar>

      <!-- <UDashboardToolbar> </UDashboardToolbar> -->
    </template>

    <template #body>
      <QuizSourceTable />
    </template>
  </UDashboardPanel>
</template>
