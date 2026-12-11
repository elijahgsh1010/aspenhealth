import { createRouter, createWebHistory } from 'vue-router'
import BillCalculatorView from '@/views/BillCalculatorView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [{ path: '/', name: 'bill-calculator', component: BillCalculatorView }],
})

export default router
