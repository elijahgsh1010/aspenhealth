<script setup lang="ts">
import type { Vaccine } from '@/api/types'
import { money } from '@/billing/format'
import SearchPicker from './SearchPicker.vue'

export interface SelectedVaccine {
  vaccine: Vaccine
  hasQualifyingCondition: boolean
}

const selected = defineModel<SelectedVaccine[]>({ required: true })
const props = defineProps<{
  vaccines: Vaccine[]
  age: number | ''
  gender: number | null
}>()

// Only ask when the answer can change the bill: age and gender do not already settle it.
function asksToConfirm(vaccine: Vaccine) {
  if (!vaccine.needsConfirmation) return false
  if (vaccine.gender && props.gender && vaccine.gender !== props.gender) return false
  if (props.age === '') return true
  if (props.age < 18) return false
  return vaccine.fromAge === null || props.age < vaccine.fromAge
}

const add = (vaccine: Vaccine) =>
  (selected.value = [...selected.value, { vaccine, hasQualifyingCondition: false }])
const remove = (id: number) => (selected.value = selected.value.filter((s) => s.vaccine.id !== id))
const confirm = (id: number, hasQualifyingCondition: boolean) =>
  (selected.value = selected.value.map((s) =>
    s.vaccine.id === id ? { ...s, hasQualifyingCondition } : s,
  ))
</script>

<template>
  <ul v-if="selected.length">
    <li v-for="{ vaccine, hasQualifyingCondition } in selected" :key="vaccine.id">
      <header>
        <span>{{ vaccine.name }}</span>
        <button
          type="button"
          class="link"
          :aria-label="`Remove ${vaccine.name}`"
          @click="remove(vaccine.id)"
        >
          Remove
        </button>
      </header>
      <small>
        {{ money(vaccine.clinicCharge) }} before GST
        <template v-if="vaccine.eligibilityNote">
          · Recommended for: {{ vaccine.eligibilityNote }}
        </template>
      </small>
      <label v-if="asksToConfirm(vaccine)" class="check">
        <input
          name="condition"
          type="checkbox"
          :checked="hasQualifyingCondition"
          @change="confirm(vaccine.id, ($event.target as HTMLInputElement).checked)"
        />
        Patient meets the eligibility criteria
      </label>
    </li>
  </ul>

  <SearchPicker
    label="Add vaccination"
    placeholder="Search a vaccine"
    :items="vaccines.filter((v) => !selected.some((s) => s.vaccine.id === v.id))"
    :item-title="(vaccine: Vaccine) => vaccine.name"
    item-value="id"
    @pick="add"
  />
</template>

<style scoped>
ul {
  list-style: none;
  margin: 0;
  padding: 0;
}

li {
  display: grid;
  gap: 0.25rem;
  padding: 0.5rem 0;
  border-bottom: 1px solid var(--border);
}

header {
  display: flex;
  justify-content: space-between;
  gap: 0.75rem;
}

small {
  color: var(--muted);
}
</style>
