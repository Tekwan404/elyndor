<script setup lang="ts">
import { computed } from 'vue'
import IconGenerator from '../icons/IconGenerator.vue'
import type { IconConfig, ItemState } from '../icons/icon.types'

const props = withDefaults(defineProps<{
  config?: IconConfig
  itemId?: string
  state?: ItemState
  size?: 'sm' | 'md' | 'lg'
}>(), {
  state: 'default',
  size: 'md'
})

const iconConfig = computed<IconConfig>(() => {
  if (props.config) return props.config
  if (props.itemId) {
    // Try to get preset - for now use default sword
    return {
      id: props.itemId,
      glyph: 'sword',
      rarity: 'Common',
      category: 'weapon'
    }
  }
  return {
    id: 'default',
    glyph: 'sword',
    category: 'weapon'
  }
})
</script>

<template>
  <div :class="['ui-item-slot', `slot-${size}`, `state-${state}`]">
    <IconGenerator 
      v-if="config || itemId"
      :config="iconConfig" 
      :size="size"
      :state="state"
    />
    <div v-else class="slot-empty"></div>
    <slot name="overlay"></slot>
  </div>
</template>

<style scoped>
.ui-item-slot {
  position: relative;
  display: inline-block;
  background: #171a14;
  border: 2px solid #414532;
  border-radius: var(--radius-md);
  padding: 2px;
}

.slot-sm {
  width: 40px;
  height: 40px;
}

.slot-md {
  width: 56px;
  height: 56px;
}

.slot-lg {
  width: 72px;
  height: 72px;
}

.state-selected {
  border-color: var(--color-gold);
  box-shadow: 0 0 12px rgba(216, 187, 104, 0.4);
}

.state-equipped::after {
  content: '✓';
  position: absolute;
  top: -4px;
  right: -4px;
  width: 16px;
  height: 16px;
  background: var(--color-gold);
  color: #171a14;
  border-radius: 50%;
  font-size: 10px;
  font-weight: bold;
  display: flex;
  align-items: center;
  justify-content: center;
}

.state-locked {
  opacity: 0.6;
}

.state-disabled {
  filter: grayscale(1);
  opacity: 0.5;
}

.state-new::before {
  content: '';
  position: absolute;
  top: -2px;
  right: -2px;
  width: 8px;
  height: 8px;
  background: var(--color-gold);
  border-radius: 50%;
  z-index: 2;
}

.slot-empty {
  width: 100%;
  height: 100%;
  background: #0b0d0a;
  border-radius: calc(var(--radius-md) - 2px);
}
</style>
