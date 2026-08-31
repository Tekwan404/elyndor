<script setup lang="ts">
import { ref, watch } from 'vue'

const props = withDefaults(defineProps<{
  tabs: { id: string; label: string; icon?: string }[]
  modelValue: string
}>(), {})

const emit = defineEmits<{ 
  'update:modelValue': [value: string]
  change: [value: string]
}>()

const activeTab = ref(props.modelValue)

watch(() => props.modelValue, (val) => {
  activeTab.value = val
})

const selectTab = (tabId: string) => {
  activeTab.value = tabId
  emit('update:modelValue', tabId)
  emit('change', tabId)
}
</script>

<template>
  <div class="ui-tabs">
    <button
      v-for="tab in tabs"
      :key="tab.id"
      :class="{ active: activeTab === tab.id }"
      @click="selectTab(tab.id)"
    >
      <span v-if="tab.icon" class="tab-icon">{{ tab.icon }}</span>
      <span class="tab-label">{{ tab.label }}</span>
    </button>
  </div>
</template>

<style scoped>
.ui-tabs {
  display: grid;
  gap: var(--space-1);
  padding: var(--space-2) 0;
}

.ui-tabs button {
  position: relative;
  overflow: hidden;
  cursor: pointer;
  padding: var(--space-3) var(--space-4);
  border: 1px solid transparent;
  border-radius: var(--radius-md);
  color: var(--color-muted);
  background: linear-gradient(180deg, #1b1f18, #11140f);
  box-shadow: inset 0 1px rgba(255, 255, 255, 0.03);
  font: 600 var(--text-sm) var(--font-body);
  transition: all 0.15s ease;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: var(--space-2);
}

.ui-tabs button:hover:not(.active) {
  background: linear-gradient(180deg, #272b20, #151712);
  color: var(--color-text);
}

.ui-tabs button.active {
  color: var(--color-gold);
  background: radial-gradient(circle at 50% 0, rgba(163, 138, 67, 0.22), transparent 72%);
  border-color: rgba(216, 187, 104, 0.3);
  text-shadow: 0 0 12px rgba(209, 184, 110, 0.34);
}

.tab-icon {
  font-size: var(--text-base);
}

.tab-label {
  letter-spacing: 0.05em;
}
</style>
