<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(defineProps<{
  variant?: 'default' | 'primary' | 'danger' | 'ghost'
  size?: 'sm' | 'md' | 'lg'
  disabled?: boolean
  loading?: boolean
  fullWidth?: boolean
}>(), {
  variant: 'default',
  size: 'md',
  disabled: false,
  loading: false,
  fullWidth: false
})

const emit = defineEmits<{ click: [] }>()

const classes = computed(() => [
  `btn-${props.variant}`,
  `btn-${props.size}`,
  { 'btn-disabled': props.disabled || props.loading },
  { 'btn-full': props.fullWidth },
  { 'btn-loading': props.loading }
])

const handleClick = () => {
  if (!props.disabled && !props.loading) {
    emit('click')
  }
}
</script>

<template>
  <button 
    :class="['ui-button', classes]" 
    :disabled="disabled || loading"
    @click="handleClick"
  >
    <span v-if="loading" class="btn-spinner"></span>
    <slot></slot>
  </button>
</template>

<style scoped>
.ui-button {
  position: relative;
  overflow: hidden;
  cursor: pointer;
  border: 1px solid #675b3e;
  border-radius: var(--radius-sm);
  color: #ede4cc;
  background: linear-gradient(180deg, #3b3528, #211e17);
  box-shadow: inset 0 1px rgba(255, 255, 255, 0.06), 0 3px 9px rgba(0, 0, 0, 0.3);
  font: 600 1rem var(--font-body);
  transition: all 0.15s ease;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: var(--space-2);
}

.ui-button:hover:not(:disabled) {
  filter: brightness(1.15);
}

.ui-button:active:not(:disabled) {
  transform: translateY(1px);
}

.ui-button:disabled {
  cursor: not-allowed;
  opacity: 0.38;
}

/* Variants */
.btn-primary {
  min-width: 145px;
  border-color: #e4cc83;
  color: #17150f;
  background: linear-gradient(#dbc47e, #9d8143);
  box-shadow: inset 0 1px rgba(255, 255, 255, 0.48), 0 4px 14px rgba(0, 0, 0, 0.5), 0 0 18px rgba(194, 156, 58, 0.14);
  font-family: var(--font-heading);
}

.btn-danger {
  border-color: #9b4f47;
  color: #ffeaea;
  background: linear-gradient(180deg, #c96c5d, #8b3d32);
}

.btn-ghost {
  border-color: transparent;
  background: transparent;
  box-shadow: none;
}

/* Sizes */
.btn-sm {
  padding: var(--space-2) var(--space-3);
  height: var(--btn-height-sm);
  font-size: var(--text-sm);
}

.btn-md {
  padding: 0.62rem 0.9rem;
  height: var(--btn-height-md);
}

.btn-lg {
  padding: var(--space-4) var(--space-6);
  height: var(--btn-height-lg);
  font-size: var(--text-lg);
}

/* States */
.btn-full {
  width: 100%;
}

.btn-loading {
  pointer-events: none;
}

.btn-spinner {
  width: 16px;
  height: 16px;
  border: 2px solid rgba(255, 255, 255, 0.3);
  border-top-color: currentColor;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>
