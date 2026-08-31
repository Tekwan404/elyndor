<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{
  variant?: 'default' | 'elevated' | 'bordered'
}>()

const classes = computed(() => [
  `panel-${props.variant || 'default'}`
])
</script>

<template>
  <div :class="['ui-panel', classes]">
    <slot></slot>
  </div>
</template>

<style scoped>
.ui-panel {
  padding: var(--space-4);
  border-radius: var(--radius-md);
}

.panel-default {
  background: var(--bg-panel);
  border: var(--border-card);
  box-shadow: var(--shadow-md);
}

.panel-elevated {
  background: linear-gradient(145deg, #272b20, #151712);
  border: 1px solid #4e4b37;
  box-shadow: var(--shadow-lg), inset 0 0 35px rgba(176, 146, 52, 0.13);
}

.panel-bordered {
  background: transparent;
  border: 2px solid var(--color-line);
}
</style>
