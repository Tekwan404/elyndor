<script setup lang="ts">
import type { AdminState, CharacterClass } from '../types'
import { classLabel } from '../localization'

defineProps<{ state: AdminState; pending: boolean }>()
const emit = defineEmits<{
  level: [level: number]; gold: [gold: number]; class: [characterClass: CharacterClass]
  resetClass: []; heal: []; reset: []
}>()
const levels = [1, 3, 5, 8, 10]
const classes: CharacterClass[] = ['Warrior', 'Mage', 'Archer']
</script>

<template>
  <section class="admin-screen">
    <span class="eyebrow">Только Development</span><h2>Панель проверки</h2>
    <div class="admin-summary">
      <div><small>Персонаж</small><b>{{ state.characterName }}</b></div><div><small>Класс</small><b>{{ classLabel(state.class) }}</b></div>
      <div><small>Уровень</small><b>{{ state.level }}</b></div><div><small>Золото</small><b>{{ state.gold }}</b></div>
      <div><small>Здоровье</small><b>{{ state.currentHealth }}/{{ state.maxHealth }}</b></div><div><small>Предметы</small><b>{{ state.inventoryCount }}</b></div>
      <div><small>Победы</small><b>{{ state.wonEncounters }}</b></div><div><small>Активные бои</small><b>{{ state.activeEncounters }}</b></div>
    </div>
    <div class="admin-block"><h3>Уровень и навыки</h3><div class="admin-actions"><button v-for="level in levels" :key="level" :disabled="pending" @click="emit('level', level)">Ур. {{ level }}</button></div></div>
    <div class="admin-block"><h3>Сменить класс</h3><div class="admin-actions"><button v-for="characterClass in classes" :key="characterClass" :disabled="pending" @click="emit('class', characterClass)">{{ classLabel(characterClass) }}</button><button :disabled="pending" @click="emit('resetClass')">Показать выбор класса</button></div></div>
    <div class="admin-block"><h3>Ресурсы</h3><div class="admin-actions"><button :disabled="pending" @click="emit('gold', 1000)">1000 золота</button><button :disabled="pending" @click="emit('gold', 10000)">10 000 золота</button><button :disabled="pending" @click="emit('heal')">Полное здоровье</button></div></div>
    <div class="danger-zone"><h3>Сброс прогресса</h3><p>Удалит бои, предметы, прогресс локаций и данжа текущего development-персонажа.</p><button :disabled="pending" @click="emit('reset')">Сбросить персонажа</button></div>
  </section>
</template>
