<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(defineProps<{
  message: string
  variant?: 'info' | 'success' | 'warning' | 'error'
  duration?: number
}>(), {
  variant: 'info',
  duration: 3000
})

const emit = defineEmits<{ close: [] }>()

const classes = computed(() => [`toast-${props.variant}`])

// Auto-close
if (props.duration > 0) {
  setTimeout(() => emit('close'), props.duration)
}
</script>

<template>
  <div :class="['ui-toast', classes]" role="alert">
    <span class="toast-message">{{ message }}</span>
    <button class="toast-close" @click="emit('close')">×</button>
  </div>
</template>

<style scoped>
.ui-toast {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: var(--space-3);
  min-width: 280px;
  max-width: 400px;
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  background: linear-gradient(145deg, #272b20, #151712);
  border-left: 3px solid var(--color-muted);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.5);
  animation: slide-in 0.3s ease;
}

.toast-info {
  border-left-color: var(--color-blue);
}

.toast-success {
  border-left-color: var(--color-green);
}

.toast-warning {
  border-left-color: var(--color-orange);
}

.toast-error {
  border-left-color: var(--color-red);
}

.toast-message {
  flex: 1;
  color: var(--color-text);
  font-size: var(--text-sm);
}

.toast-close {
  width: 24px;
  height: 24px;
  padding: 0;
  border: none;
  border-radius: 50%;
  color: var(--color-muted);
  background: transparent;
  font-size: 18px;
  line-height: 1;
  opacity: 0.7;
}

.toast-close:hover {
  opacity: 1;
  color: var(--color-text);
}

@keyframes slide-in {
  from {
    transform: translateX(100%);
    opacity: 0;
  }
  to {
    transform: translateX(0);
    opacity: 1;
  }
}
</style>
