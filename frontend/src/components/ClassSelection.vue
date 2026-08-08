<script setup lang="ts">
import type { CharacterClass, ClassOption } from '../types'

defineProps<{ classes: ClassOption[]; pending: boolean }>()
const emit = defineEmits<{ select: [characterClass: CharacterClass] }>()
const icons: Record<CharacterClass, string> = { Warrior: '⚔', Mage: '✦', Archer: '➶' }
</script>

<template>
  <div class="onboarding">
    <section class="class-selection">
      <span class="eyebrow">Начало пути</span>
      <h2>Выберите класс</h2>
      <p class="intro">Выбор постоянный. Каждый класс получает два навыка сразу, остальные открываются на 3, 5 и 8 уровнях.</p>
      <article v-for="option in classes" :key="option.class" class="class-card">
        <div class="class-icon">{{ icons[option.class] }}</div>
        <div class="class-copy">
          <h3>{{ option.name }}</h3>
          <p>{{ option.description }}</p>
          <div class="class-stats">
            <span>Сила {{ option.strength }}</span><span>Ловкость {{ option.dexterity }}</span>
            <span>Интеллект {{ option.intelligence }}</span><span>Живучесть {{ option.vitality }}</span>
          </div>
        </div>
        <button class="primary" :disabled="pending" @click="emit('select', option.class)">Выбрать</button>
      </article>
    </section>
  </div>
</template>
