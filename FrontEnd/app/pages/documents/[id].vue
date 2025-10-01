<script setup lang="ts">
const { deleteDocument, updateDocument } = useDocumentStore()
const { categories, document } = storeToRefs(useDocumentStore())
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

      <!-- <UDashboardToolbar>
        <template #left>
          UDashboardToolbar #left
        </template>
        <template #right>
          <LearningMaterialsAddModal />
        </template>
      </UDashboardToolbar> -->
    </template>

    <template #body>
      <div class="grid grid-cols-2 gap-4 h-full">
        <div class="p-2 rounded flex flex-col h-full">
          {{ $route.params.id }}
          <UForm
            :validate="validateForm"
            :state="formState"
            class="space-y-4 mx-auto max-w-5xl h-full flex flex-1 flex-col"
            @submit="onSubmit"
            @error="onError"
          >
            <div class="flex gap-8 w-full">
              <UFormField label="Pealkiri" name="title" class="w-full">
                <UInput
                  v-model="formState.title"
                  placeholder="Add title"
                  class="w-full"
                />
              </UFormField>
              <UFormField label="Valdkond" name="category" class="w-full">
                <USelectMenu
                  v-model="formState.category"
                  placeholder="Choose category or Create new"
                  create-item
                  :items="selectCategories"
                  class="w-full"
                  @create="onCreateCategory"
                />
              </UFormField>
            </div>
            <UFormField label="Sisu" name="content">
              <UTextarea
                v-model="formState.content"
                placeholder="Add comprehensive text for generating quoestions"
                :rows="textareaRows"
                class="w-full h-full"
              />
            </UFormField>
            <UButton type="submit" class="w-fit justify-center">
              <RecallLogo color="default" size="size-6" />
              <span> Genereeri küsimused </span>
            </UButton>
          </UForm>
        </div>
        <div class="p-2 rounded">Right column content</div>
      </div>
    </template>
  </UDashboardPanel>
</template>
