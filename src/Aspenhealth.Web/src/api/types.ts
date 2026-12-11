// Mirrors the backend DTOs. The API serialises enums as numbers.
export const ChasCardTier = {
  None: 1,
  'CHAS Green': 2,
  'CHAS Orange': 3,
  'CHAS Blue': 4,
  'Public Assistance': 5,
} as const
export type ChasCardTier = (typeof ChasCardTier)[keyof typeof ChasCardTier]

export const Gender = { Female: 1, Male: 2 } as const

export const DiagnosisType = { Acute: 1, Chronic: 2 } as const

export const chasTierLabels: Record<number, string> = {
  1: 'No CHAS card',
  2: 'CHAS Green',
  3: 'CHAS Orange',
  4: 'CHAS Blue',
  5: 'Merdeka Generation',
  6: 'Merdeka Generation',
  7: 'Pioneer Generation',
  8: 'Pioneer Generation',
  9: 'Public Assistance',
}

export const visitTypeLabels: Record<number, string> = {
  1: 'Acute visit',
  2: 'Simple chronic visit',
  3: 'Complex chronic visit',
}

export const schemeLabels: Record<number, string> = {
  0: 'No CHAS or HSG subsidy',
  1: 'CHAS',
  2: 'Healthier SG Chronic Tier',
}

export interface MedicalCondition {
  conceptId: number
  usPreferredTerm: string
  type: string
  isCDMP: boolean
}

export interface Drug {
  id: number
  category: string
  medication: string
  subsidy: string
  unit: string
  unitPrice: number
  quantity: number
}

export interface Vaccine {
  id: number
  name: string
  eligibilityNote: string
  clinicCharge: number
  gender: number | null
  fromAge: number | null
  needsConfirmation: boolean
}

export interface CreateVisit {
  age: number
  gender?: number
  chasCardTier: ChasCardTier
  isHsg: boolean
  medisaveBalance: number
  diagnoses: {
    conceptId: number
    diagnosisType: number
    hasComplication: boolean
    prescriptions: { drugId: number }[]
  }[]
  vaccinations: { vaccineId: number; hasQualifyingCondition: boolean }[]
}

export interface InvoiceLine {
  code: string
  description: string | null
  lineType: string
  price: number
  quantity: number
  lineTotal: number
  // Set on lines with their own subsidy (vaccines). Visit subsidies are only on the invoice totals.
  discount: number | null
  gstAbsorbed: number | null
  subsidyNote?: string | null
}

export interface Invoice {
  chasTier: number
  visitType: number
  appliedScheme: number
  invoiceLineItem: InvoiceLine[]
  subTotal: number
  gstRate: number
  tax: number
  total: number
  discount: number
  gstAbsorbed: number
  netPayable: number
  medisaveDeduction: number
  cashPayable: number
}
