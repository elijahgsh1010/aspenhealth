import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { VAutocomplete, VSelect } from 'vuetify/components'
import vuetify from '../plugins/vuetify'
import BillCalculatorView from '../views/BillCalculatorView.vue'

const hypertension = {
  conceptId: 59621000,
  usPreferredTerm: 'Essential hypertension',
  type: 'Chronic',
  isCDMP: true,
}
const tablet = {
  id: 11,
  category: 'Long-term (chronic) medicine',
  medication: 'Test tablet',
  subsidy: 'SDL',
  unit: 'tablet',
  unitPrice: 0.35,
  quantity: 30,
}
const invoice = {
  chasTier: 3,
  visitType: 2,
  appliedScheme: 1,
  invoiceLineItem: [],
  subTotal: 32.5,
  gstRate: 0.09,
  tax: 2.93,
  total: 35.43,
  discount: 20,
  gstAbsorbed: 0,
  netPayable: 15.43,
  medisaveDeduction: 10,
  cashPayable: 5.43,
}

function stubApi() {
  const fetchMock = vi.fn<typeof fetch>(async (input) => {
    const url = String(input)
    const body = url.endsWith('conditions')
      ? [hypertension]
      : url.endsWith('drugs')
        ? [tablet]
        : invoice
    return new Response(JSON.stringify(body))
  })
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

async function fillAndCalculate() {
  const wrapper = mount(BillCalculatorView, { global: { plugins: [vuetify] } })
  await flushPromises()

  await wrapper.get('[name=age]').setValue('45')
  await wrapper.getComponent(VSelect).setValue(3)
  await wrapper.get('[name=hsg]').setValue(true)
  await wrapper.get('[name=medisave]').setValue('10')
  // The diagnosis picker comes first on the page until a diagnosis adds its own medication picker.
  await wrapper.getComponent(VAutocomplete).setValue(hypertension)
  await wrapper.getComponent(VAutocomplete).setValue(tablet)
  await wrapper.get('form').trigger('submit')
  await flushPromises()

  return wrapper
}

describe('BillCalculatorView', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('sends the visit and shows the amounts from the API', async () => {
    const fetchMock = stubApi()

    const wrapper = await fillAndCalculate()

    const [url, init] = fetchMock.mock.calls.at(-1)!
    expect(url).toBe('/api/billing/calculate')
    expect(JSON.parse(init!.body as string)).toEqual({
      age: 45,
      chasCardTier: 3,
      isHsg: true,
      medisaveBalance: 10,
      diagnoses: [
        {
          conceptId: 59621000,
          diagnosisType: 2,
          hasComplication: false,
          prescriptions: [{ drugId: 11 }],
        },
      ],
    })
    expect(wrapper.get('[data-testid=net-payable]').text()).toBe('$15.43')
    expect(wrapper.get('[data-testid=cash]').text()).toBe('$5.43')
  })

  it('clears the bill when an input changes', async () => {
    stubApi()
    const wrapper = await fillAndCalculate()

    await wrapper.get('[name=age]').setValue('70')

    expect(wrapper.find('[data-testid=net-payable]').exists()).toBe(false)
  })
})
