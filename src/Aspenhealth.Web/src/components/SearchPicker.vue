<script setup lang="ts" generic="T extends object">
import { nextTick, shallowRef, useId } from 'vue'

// A searchable dropdown that hands over the chosen item and empties itself, ready for the next one.
defineProps<{
  label: string
  placeholder: string
  items: T[]
  itemTitle: (item: T) => string
  itemValue: keyof T & string
}>()
const emit = defineEmits<{ pick: [item: T] }>()

const id = useId()
const picked = shallowRef<T | null>(null)
const search = shallowRef('')

async function onPick(item: T | null) {
  if (!item) return

  picked.value = item
  emit('pick', item)
  await nextTick()
  picked.value = null
  // Vuetify leaves the chosen title in the box while it has focus, so empty it too.
  search.value = ''
}
</script>

<template>
  <div class="field">
    <label :for="id">{{ label }}</label>
    <v-autocomplete
      v-model:search="search"
      :id="id"
      :model-value="picked"
      :items="items"
      :item-title="itemTitle"
      :item-value="itemValue"
      :placeholder="placeholder"
      return-object
      auto-select-first
      @update:model-value="onPick"
    />
  </div>
</template>
