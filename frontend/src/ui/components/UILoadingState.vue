<script setup lang="ts">
const props = withDefaults(defineProps<{
  variant?: 'spinner' | 'skeleton' | 'pulse'
  size?: 'sm' | 'md' | 'lg'
  text?: string
}>(), {
  variant: 'spinner',
  size: 'md'
})
</script>

<template>
  <div :class="['ui-loading', `loading-${variant}`, `size-${size}`]">
    <div v-if="variant === 'spinner'" class="loading-spinner"></div>
    <div v-else-if="variant === 'skeleton'" class="loading-skeleton">
      <div class="skeleton-line" v-for="i in 3" :key="i"></div>
    </div>
    <div v-else-if="variant === 'pulse'" class="loading-pulse"></div>
    <p v-if="text" class="loading-text">{{ text }}</p>
  </div>
</template>

<style scoped>
.ui-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: var(--space-3);
  padding: var(--space-6);
}

/* Spinner */
.loading-spinner {
  width: 40px;
  height: 40px;
  border: 3px solid rgba(216, 187, 104, 0.2);
  border-top-color: var(--color-gold);
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

.size-sm .loading-spinner {
  width: 24px;
  height: 24px;
  border-width: 2px;
}

.size-lg .loading-spinner {
  width: 56px;
  height: 56px;
  border-width: 4px;
}

/* Skeleton */
.loading-skeleton {
  width: 100%;
  max-width: 300px;
}

.skeleton-line {
  height: 16px;
  margin-bottom: var(--space-2);
  background: linear-gradient(90deg, #1b1f18 0%, #272b20 50%, #1b1f18 100%);
  border-radius: var(--radius-sm);
  animation: shimmer 1.5s infinite;
  background-size: 200% 100%;
}

.skeleton-line:last-child {
  margin-bottom: 0;
}

.skeleton-line:nth-child(2) {
  width: 80%;
}

.skeleton-line:nth-child(3) {
  width: 60%;
}

/* Pulse */
.loading-pulse {
  width: 48px;
  height: 48px;
  background: var(--color-gold);
  border-radius: 50%;
  opacity: 0.3;
  animation: pulse 1.5s ease-in-out infinite;
}

/* Text */
.loading-text {
  color: var(--color-muted);
  font-size: var(--text-sm);
  text-align: center;
}

/* Animations */
@keyframes spin {
  to { transform: rotate(360deg); }
}

@keyframes shimmer {
  0% { background-position: 200% 0; }
  100% { background-position: -200% 0; }
}

@keyframes pulse {
  0%, 100% {
    transform: scale(0.8);
    opacity: 0.3;
  }
  50% {
    transform: scale(1.2);
    opacity: 0.6;
  }
}
</style>
