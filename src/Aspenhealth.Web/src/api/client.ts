import type { CreateVisit, Drug, Invoice, MedicalCondition, Vaccine } from './types'

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(path, init)
  if (!response.ok) {
    throw new Error(`${path} failed with status ${response.status}`)
  }
  return (await response.json()) as T
}

export const getConditions = () => request<MedicalCondition[]>('/api/medical/conditions')

export const getDrugs = () => request<Drug[]>('/api/medical/drugs')

export const getVaccines = () => request<Vaccine[]>('/api/medical/vaccinations')

export const calculateBill = (visit: CreateVisit) =>
  request<Invoice>('/api/billing/calculate', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(visit),
  })
