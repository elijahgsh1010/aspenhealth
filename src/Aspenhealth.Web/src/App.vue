<script setup lang="ts">
import { RouterView } from 'vue-router'
import logo from '@/assets/aspen-health-logo.png'
</script>

<template>
  <header class="bar">
    <img :src="logo" alt="Aspen Health" />
    <h1>Bill calculator</h1>
  </header>
  <main>
    <RouterView />
  </main>
</template>

<style scoped>
.bar {
  display: flex;
  align-items: center;
  gap: 1.5rem;
  background: #fff;
  border-bottom: 4px solid var(--brand);
  padding: 0.5rem 1.5rem;
}

img {
  height: 56px;
}

h1 {
  margin: 0;
  color: var(--brand);
  font-size: 1.25rem;
}

main {
  max-width: 72rem;
  margin: 0 auto;
  padding: 1.5rem;
}
</style>
