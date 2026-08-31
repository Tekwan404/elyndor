<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(defineProps<{
  modelValue: boolean
  closable?: boolean
  title?: string
}>(), {
  closable: true
})

const emit = defineEmits<{ 
  'update:modelValue': [value: boolean]
  close: []
}>()

const isOpen = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const closeModal = () => {
  if (props.closable) {
    emit('close')
    emit('update:modelValue', false)
  }
}
</script>

<template>
  <Teleport to="body">
    <Transition name="modal-fade">
      <div v-if="isOpen" class="modal-overlay" @click.self="closeModal">
        <div class="ui-modal">
          <header v-if="title || closable" class="modal-header">
            <h3 v-if="title">{{ title }}</h3>
            <button v-if="closable" class="modal-close" @click="closeModal">×</button>
          </header>
          <div class="modal-content">
            <slot></slot>
          </div>
          <footer v-if="$slots.footer" class="modal-footer">
            <slot name="footer"></slot>
          </footer>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.modal-overlay {
  position: fixed;
  inset: 0;
  z-index: var(--z-modal);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: var(--space-4);
  background: rgba(0, 0, 0, 0.7);
  backdrop-filter: blur(4px);
}

.ui-modal {
  position: relative;
  width: 100%;
  max-width: 500px;
  max-height: 80vh;
  overflow: auto;
  background: linear-gradient(145deg, #272b20, #151712);
  border: 1px solid #675f43;
  border-radius: var(--radius-lg);
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.6), inset 0 0 40px rgba(0, 0, 0, 0.4);
}

.modal-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: var(--space-4) var(--space-5);
  border-bottom: 1px solid #343528;
}

.modal-header h3 {
  margin: 0;
  color: var(--color-gold);
  font-family: var(--font-heading);
  font-size: var(--text-lg);
}

.modal-close {
  width: 32px;
  height: 32px;
  padding: 0;
  border: 1px solid #514a35;
  border-radius: 50%;
  color: var(--color-muted);
  background: transparent;
  font-size: var(--text-xl);
  line-height: 1;
}

.modal-close:hover {
  color: var(--color-text);
  border-color: var(--color-gold);
}

.modal-content {
  padding: var(--space-5);
}

.modal-footer {
  display: flex;
  gap: var(--space-3);
  justify-content: flex-end;
  padding: var(--space-4) var(--space-5);
  border-top: 1px solid #343528;
}

/* Transitions */
.modal-fade-enter-active,
.modal-fade-leave-active {
  transition: opacity 0.2s ease;
}

.modal-fade-enter-active .ui-modal,
.modal-fade-leave-active .ui-modal {
  transition: transform 0.2s ease;
}

.modal-fade-enter-from,
.modal-fade-leave-to {
  opacity: 0;
}

.modal-fade-enter-from .ui-modal,
.modal-fade-leave-to .ui-modal {
  transform: scale(0.95) translateY(-10px);
}
</style>
