<script setup lang="ts">
import { computed, onMounted, reactive, ref, useId, watch } from 'vue'
import { calculateBill, getConditions, getDrugs, getVaccines } from '@/api/client'
import {
  ChasCardTier,
  DiagnosisType,
  Gender,
  type CreateVisit,
  type Drug,
  type Invoice,
  type MedicalCondition,
  type Vaccine,
} from '@/api/types'
import DiagnosisCard, { type Diagnosis } from '@/components/DiagnosisCard.vue'
import InvoiceSummary from '@/components/InvoiceSummary.vue'
import SearchPicker from '@/components/SearchPicker.vue'
import VaccinationList, { type SelectedVaccine } from '@/components/VaccinationList.vue'

const patient = reactive({
  age: '' as number | '',
  gender: null as number | null,
  chasCardTier: ChasCardTier.None as ChasCardTier,
  isHsg: false,
  medisaveBalance: '' as number | '',
})
const diagnoses = ref<Diagnosis[]>([])
const vaccinations = ref<SelectedVaccine[]>([])
const chasId = useId()
const chasOptions = Object.entries(ChasCardTier).map(([title, value]) => ({ title, value }))
const genderId = useId()
const genderOptions = Object.entries(Gender).map(([title, value]) => ({ title, value }))

const conditions = ref<MedicalCondition[]>([])
const drugs = ref<Drug[]>([])
const vaccines = ref<Vaccine[]>([])
const invoice = ref<Invoice>()
const error = ref('')
const busy = ref(false)

const availableConditions = computed(() =>
  conditions.value
    .filter((c) => !diagnoses.value.some((d) => d.condition.conceptId === c.conceptId))
    .sort((a, b) => a.usPreferredTerm.localeCompare(b.usPreferredTerm)),
)

onMounted(async () => {
  try {
    ;[conditions.value, drugs.value, vaccines.value] = await Promise.all([
      getConditions(),
      getDrugs(),
      getVaccines(),
    ])
  } catch {
    error.value =
      'Could not load conditions, drugs and vaccines. Check that the API is running, then reload.'
  }
})

// A bill on screen must always match the inputs next to it.
let version = 0
watch(
  [patient, diagnoses, vaccinations],
  () => {
    version++
    invoice.value = undefined
    error.value = ''
  },
  { deep: true },
)

const hasItems = computed(() => diagnoses.value.length > 0 || vaccinations.value.length > 0)

const needsGender = computed(() => vaccinations.value.length > 0 && !patient.gender)

const hsgEligible = computed(() => patient.age !== '' && Number(patient.age) >= 40)

watch(
  () => patient.age,
  () => {
    if (!hsgEligible.value) patient.isHsg = false
  },
)

const addDiagnosis = (condition: MedicalCondition) =>
  diagnoses.value.push({ condition, hasComplication: false, drugs: [] })

const conditionTitle = (c: MedicalCondition) => `${c.usPreferredTerm}${c.isCDMP ? ' (CDMP)' : ''}`

async function submit() {
  if (patient.age === '' || !hasItems.value || needsGender.value) return

  const visit: CreateVisit = {
    age: patient.age,
    gender: patient.gender ?? undefined,
    chasCardTier: patient.chasCardTier,
    isHsg: patient.isHsg,
    medisaveBalance: patient.medisaveBalance || 0,
    diagnoses: diagnoses.value.map((d) => ({
      conceptId: d.condition.conceptId,
      diagnosisType: d.condition.type === 'Chronic' ? DiagnosisType.Chronic : DiagnosisType.Acute,
      hasComplication: d.hasComplication,
      prescriptions: d.drugs.map((drug) => ({ drugId: drug.id })),
    })),
    vaccinations: vaccinations.value.map((v) => ({
      vaccineId: v.vaccine.id,
      hasQualifyingCondition: v.hasQualifyingCondition,
    })),
  }

  const requested = version
  busy.value = true
  error.value = ''
  try {
    const result = await calculateBill(visit)
    if (requested === version) invoice.value = result
  } catch {
    if (requested === version) error.value = 'Could not calculate the bill. Check the API logs.'
  } finally {
    busy.value = false
  }
}
</script>

<template>
  <form class="layout" @submit.prevent="submit">
    <div class="column">
      <section class="panel">
        <h2>Patient</h2>
        <div class="grid">
          <label class="field">
            <span>Age</span>
            <input
              v-model="patient.age"
              name="age"
              type="number"
              min="0"
              max="130"
              step="1"
              required
            />
          </label>
          <div class="field">
            <label :for="genderId">Gender</label>
            <v-select
              :id="genderId"
              v-model="patient.gender"
              :items="genderOptions"
              placeholder="Select"
            />
          </div>
          <div class="field">
            <label :for="chasId">Card</label>
            <v-select :id="chasId" v-model="patient.chasCardTier" :items="chasOptions" />
          </div>
          <label class="field">
            <span>MediSave balance (S$)</span>
            <input
              v-model="patient.medisaveBalance"
              name="medisave"
              type="number"
              min="0"
              max="1000000"
              step="0.01"
              placeholder="0.00"
            />
          </label>
          <label class="check">
            <input v-model="patient.isHsg" name="hsg" type="checkbox" :disabled="!hsgEligible" />
            Enrolled in Healthier SG
          </label>
        </div>
      </section>

      <section class="panel">
        <h2>Diagnosis and prescription</h2>
        <DiagnosisCard
          v-for="(diagnosis, index) in diagnoses"
          :key="diagnosis.condition.conceptId"
          :model-value="diagnosis"
          @update:model-value="diagnoses[index] = $event"
          :drugs="drugs"
          @remove="diagnoses.splice(index, 1)"
        />
        <SearchPicker
          label="Add diagnosis"
          placeholder="Search a condition"
          :items="availableConditions"
          :item-title="conditionTitle"
          item-value="conceptId"
          @pick="addDiagnosis"
        />
      </section>

      <section class="panel">
        <h2>Vaccination</h2>
        <VaccinationList
          v-model="vaccinations"
          :vaccines="vaccines"
          :age="patient.age"
          :gender="patient.gender"
        />
      </section>
    </div>

    <aside class="panel summary" aria-live="polite">
      <h2>Bill</h2>
      <p v-if="error" class="error" role="alert">{{ error }}</p>
      <InvoiceSummary v-if="invoice" :invoice="invoice" />
      <p v-else class="hint">
        Enter the patient, add a diagnosis or a vaccination, then calculate.
      </p>
      <p v-if="needsGender" class="hint">Choose the patient's gender to bill a vaccination.</p>
      <button type="submit" class="primary" :disabled="busy || !hasItems || needsGender">
        {{ busy ? 'Calculating…' : 'Calculate bill' }}
      </button>
    </aside>
  </form>
</template>

<style scoped>
.layout {
  display: grid;
  grid-template-columns: minmax(0, 3fr) minmax(0, 2fr);
  gap: 1.5rem;
  align-items: start;
}

.column,
.panel {
  display: grid;
  gap: 1rem;
}

.grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(12rem, 1fr));
  gap: 1rem;
  align-items: end;
}

.hint {
  color: var(--muted);
  margin: 0;
}

.error {
  color: var(--danger);
  margin: 0;
}

@media (max-width: 800px) {
  .layout {
    grid-template-columns: minmax(0, 1fr);
  }
}
</style>
