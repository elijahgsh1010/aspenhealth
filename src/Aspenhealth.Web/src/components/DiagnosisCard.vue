<script setup lang="ts">
import type { Drug, MedicalCondition } from '@/api/types'
import { money } from '@/billing/format'
import SearchPicker from './SearchPicker.vue'

export interface Diagnosis {
  condition: MedicalCondition
  hasComplication: boolean
  drugs: Drug[]
}

const diagnosis = defineModel<Diagnosis>({ required: true })
defineProps<{ drugs: Drug[] }>()
defineEmits<{ remove: [] }>()

function update(changes: Partial<Diagnosis>) {
  diagnosis.value = { ...diagnosis.value, ...changes }
}

const addDrug = (drug: Drug) => update({ drugs: [...diagnosis.value.drugs, drug] })
const removeDrug = (id: number) =>
  update({ drugs: diagnosis.value.drugs.filter((d) => d.id !== id) })
</script>

<template>
  <article class="diagnosis">
    <header>
      <h3>{{ diagnosis.condition.usPreferredTerm }}</h3>
      <span class="tag">{{ diagnosis.condition.isCDMP ? 'CDMP' : diagnosis.condition.type }}</span>
      <button type="button" class="link" @click="$emit('remove')">Remove</button>
    </header>

    <label v-if="diagnosis.condition.isCDMP" class="check">
      <input
        type="checkbox"
        :checked="diagnosis.hasComplication"
        @change="update({ hasComplication: ($event.target as HTMLInputElement).checked })"
      />
      Has a recognised complication
    </label>

    <ul v-if="diagnosis.drugs.length">
      <li v-for="drug in diagnosis.drugs" :key="drug.id">
        <div>
          {{ drug.medication }}
          <small>
            {{ drug.quantity }} {{ drug.unit }} × {{ money(drug.unitPrice) }} =
            {{ money(drug.quantity * drug.unitPrice) }} before GST
          </small>
        </div>
        <span v-if="drug.subsidy === 'SDL' || drug.subsidy === 'MAF'" class="tag">
          {{ drug.subsidy }}
        </span>
        <button
          type="button"
          class="link"
          :aria-label="`Remove ${drug.medication}`"
          @click="removeDrug(drug.id)"
        >
          Remove
        </button>
      </li>
    </ul>

    <SearchPicker
      label="Add medication"
      placeholder="Search a drug name"
      :items="drugs.filter((d) => !diagnosis.drugs.some((added) => added.id === d.id))"
      :item-title="(drug: Drug) => drug.medication"
      item-value="id"
      @pick="addDrug"
    />
  </article>
</template>

<style scoped>
.diagnosis {
  border: 1px solid var(--border);
  border-left: 4px solid var(--brand);
  border-radius: 6px;
  padding: 1rem;
  display: grid;
  gap: 0.75rem;
}

header,
li {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

h3 {
  margin: 0;
  font-size: 1rem;
}

header .link,
li > div {
  margin-right: auto;
}

header .link {
  margin: 0 0 0 auto;
}

ul {
  list-style: none;
  margin: 0;
  padding: 0;
}

li {
  padding: 0.5rem 0;
  border-bottom: 1px solid var(--border);
}

small {
  display: block;
  color: var(--muted);
}
</style>
