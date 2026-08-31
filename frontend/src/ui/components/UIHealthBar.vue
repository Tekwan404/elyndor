<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(defineProps<{
  value: number
  max?: number
  variant?: 'health' | 'mana' | 'progress' | 'enemy'
  showLabel?: boolean
  label?: string
}>(), {
  max: 100,
  variant: 'health',
  showLabel: false
})

const percentage = computed(() => Math.max(0, Math.min(100, (props.value / props.max) * 100)))

const barClass = computed(() => [
  `bar-${props.variant}`
])
</script>

<template>
  <div class="ui-health-bar">
    <div v-if="showLabel && label" class="bar-label">{{ label }}</div>
    <div class="bar-container">
      <div :class="['bar-fill', barClass]" :style="{ width: `${percentage}%` }"></div>
    </div>
    <div v-if="showLabel" class="bar-values">{{ value }} / {{ max }}</div>
  </div>
</template>

<style scoped>
.ui-health-bar {
  display: flex;
  flex-direction: column;
  gap: var(--space-2);
}

.bar-container {
  height: 8px;
  overflow: hidden;
  border: 1px solid #514b37;
  border-radius: var(--radius-lg);
  background: #080907;
  box-shadow: inset 0 1px 3px rgba(0, 0, 0, 0.5);
}

.bar-fill {
  height: 100%;
  border-radius: var(--radius-lg);
  transition: width 0.25s ease;
}

.bar-health {
  background: linear-gradient(90deg, #65994d, #9dce72);
}

.bar-mana {
  background: linear-gradient(90deg, #345e9d, var(--color-blue));
}

.bar-progress {
  background: linear-gradient(90deg, #76642f, var(--color-gold));
}

.bar-enemy {
  background: linear-gradient(90deg, #76291f, var(--color-red));
}

.bar-label {
  display: flex;
  justify-content: space-between;
  color: var(--color-muted);
  font-size: var(--text-xs);
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.bar-values {
  color: var(--color-text);
  font-size: var(--text-sm);
  text-align: right;
}
</style>
