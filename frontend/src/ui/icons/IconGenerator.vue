<script setup lang="ts">
import { computed } from 'vue'
import type { IconConfig, ItemState } from './icon.types'
import { renderIcon } from './icon-renderer'

const props = withDefaults(defineProps<{
  config: IconConfig
  size?: 'sm' | 'md' | 'lg'
  state?: ItemState
}>(), {
  size: 'md',
  state: 'default'
})

const svgContent = computed(() => {
  const config: IconConfig = { ...props.config, state: props.state }
  return renderIcon(config)
})

const sizeClass = computed(() => ({
  'icon-sm': props.size === 'sm',
  'icon-md': props.size === 'md',
  'icon-lg': props.size === 'lg'
}))
</script>

<template>
  <div 
    class="icon-generator" 
    :class="sizeClass"
    v-html="svgContent"
  />
</template>

<style scoped>
.icon-generator {
  display: inline-block;
  line-height: 0;
}

.icon-sm {
  width: 32px;
  height: 32px;
}

.icon-md {
  width: 48px;
  height: 48px;
}

.icon-lg {
  width: 64px;
  height: 64px;
}

.icon-generator :deep(svg) {
  width: 100%;
  height: 100%;
}
</style>
