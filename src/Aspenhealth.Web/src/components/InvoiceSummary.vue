<script setup lang="ts">
import { computed } from 'vue'
import { chasTierLabels, schemeLabels, visitTypeLabels, type Invoice } from '@/api/types'
import { money } from '@/billing/format'

const props = defineProps<{ invoice: Invoice }>()

const vaccinationOnly = computed(
  () =>
    props.invoice.invoiceLineItem.length > 0 &&
    props.invoice.invoiceLineItem.every((line) => line.lineType === 'Vaccination'),
)
</script>

<template>
  <div class="invoice">
    <p class="tags">
      <span class="tag">
        {{ vaccinationOnly ? 'Vaccination only' : visitTypeLabels[invoice.visitType] }}
      </span>
      <span class="tag">{{ chasTierLabels[invoice.chasTier] }}</span>
      <span class="tag">Applied: {{ schemeLabels[invoice.appliedScheme] }}</span>
    </p>

    <table>
      <thead>
        <tr>
          <th>Item</th>
          <th>Qty</th>
          <th>Amount</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="(line, index) in invoice.invoiceLineItem" :key="index">
          <td>
            {{ line.description ?? line.code }}
            <small v-if="line.discount || line.gstAbsorbed">
              Vaccine subsidy −{{ money((line.discount ?? 0) + (line.gstAbsorbed ?? 0)) }} incl. GST
            </small>
            <small v-if="line.subsidyNote">{{ line.subsidyNote }}</small>
          </td>
          <td>{{ line.quantity }}</td>
          <td>{{ money(line.lineTotal) }}</td>
        </tr>
      </tbody>
    </table>

    <dl>
      <div>
        <dt>Subtotal</dt>
        <dd>{{ money(invoice.subTotal) }}</dd>
      </div>
      <div>
        <dt>GST ({{ Math.round(invoice.gstRate * 100) }}%)</dt>
        <dd>{{ money(invoice.tax) }}</dd>
      </div>
      <div>
        <dt>Total</dt>
        <dd>{{ money(invoice.total) }}</dd>
      </div>
      <div>
        <dt>Less subsidy</dt>
        <dd>−{{ money(invoice.discount) }}</dd>
      </div>
      <div>
        <dt>Less GST absorbed</dt>
        <dd>−{{ money(invoice.gstAbsorbed) }}</dd>
      </div>
      <div class="net">
        <dt>Net payable</dt>
        <dd data-testid="net-payable">{{ money(invoice.netPayable) }}</dd>
      </div>
      <div>
        <dt>Paid by MediSave</dt>
        <dd data-testid="medisave">−{{ money(invoice.medisaveDeduction) }}</dd>
      </div>
      <div class="cash">
        <dt>Cash to pay</dt>
        <dd data-testid="cash">{{ money(invoice.cashPayable) }}</dd>
      </div>
    </dl>

    <p class="note">
      MediSave is an estimate for chronic (CDMP) charges. It assumes a Singapore Citizen or PR, no
      claims yet this year, and for Healthier SG patients, a visit to their enrolled clinic.
    </p>
  </div>
</template>

<style scoped>
.tags {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  margin-top: 0;
}

table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.9rem;
}

th,
td {
  text-align: right;
  padding: 0.4rem 0 0.4rem 0.5rem;
  border-bottom: 1px solid var(--border);
  vertical-align: top;
}

th:first-child,
td:first-child {
  text-align: left;
  padding-left: 0;
}

td small {
  display: block;
  color: var(--muted);
}

dl div {
  display: flex;
  justify-content: space-between;
  padding: 0.2rem 0;
}

dd {
  margin: 0;
  font-variant-numeric: tabular-nums;
}

.net {
  background: var(--brand);
  color: #fff;
  font-size: 1.25rem;
  font-weight: 700;
  padding: 0.75rem;
  border-radius: 6px;
  margin: 0.5rem 0;
}

.cash {
  font-weight: 700;
  border-top: 1px solid var(--border);
  padding-top: 0.5rem;
}

.note {
  color: var(--muted);
  font-size: 0.8rem;
  margin-bottom: 0;
}
</style>
