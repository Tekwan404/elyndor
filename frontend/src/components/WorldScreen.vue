<script setup lang="ts">
import type { Character, CombatAction, CombatEvent, Encounter, Location, RecoveryQuote } from '../types'
import CombatPanel from './CombatPanel.vue'

defineProps<{ character: Character; locations: Location[]; encounter: Encounter | null; pending: boolean; message: string; events: CombatEvent[]; recoveryQuote: RecoveryQuote | null }>()
const emit = defineEmits<{
  travel: [location: Location]; enterCity: []; hunt: []; boss: []; recover: []; act: [action: CombatAction]
  skill: [skillId: string]; next: []; continueDungeon: []; viewLoot: [itemId: string]
}>()
</script>

<template>
  <section class="world-screen">
    <span class="eyebrow">Дороги Элиндора</span><h2>Мир</h2>
    <article v-for="location in locations" :key="location.id" class="location" :class="{ current: location.isCurrent, locked: !location.isUnlocked }">
      <div class="location-copy">
        <small>{{ location.type === 'City' ? 'Безопасное место' : `Уровни ${location.recommendedLevelMin}–${location.recommendedLevelMax}` }}</small>
        <h3>{{ location.name }}</h3><p>{{ location.description }}</p>
        <div v-if="location.type === 'CombatZone'" class="region-progress">
          <span>Побед: {{ location.victories }}</span>
          <span v-if="location.bossDefeated" class="boss-defeated">Босс побеждён</span>
          <span v-else>{{ location.bossName }}: {{ Math.min(location.victories, location.bossUnlockVictories) }}/{{ location.bossUnlockVictories }}</span>
        </div>
      </div>
      <span v-if="!location.isUnlocked" class="lock">✧ {{ location.lockedReason || 'Закрыто' }}</span>
      <button v-else-if="!location.isCurrent" :disabled="pending" @click="emit('travel', location)">Отправиться</button>
      <button v-else-if="location.type === 'City'" :disabled="pending" @click="emit('enterCity')">Войти</button>
      <span v-else class="current-label">Вы здесь</span>
    </article>

    <CombatPanel v-if="encounter" :encounter="encounter" :pending="pending" :message="message" :events="events"
      @act="emit('act', $event)" @skill="emit('skill', $event)" @next="emit('next')" @recover="emit('recover')"
      @continue-dungeon="emit('continueDungeon')" @view-loot="emit('viewLoot', $event)" />
    <div v-else class="action-panel">
      <template v-if="character.currentHealth < character.stats.maxHealth">
        <p>Перед следующей охотой нужно залечить раны.</p>
        <button :disabled="pending || !recoveryQuote?.canAfford" @click="emit('recover')">Восстановиться полностью · {{ recoveryQuote?.cost ?? '…' }} ◆</button>
        <small v-if="recoveryQuote && !recoveryQuote.canAfford">Недостаточно золота. Побеждайте слабых врагов и продавайте трофеи.</small>
      </template>
      <template v-if="locations.find(x => x.isCurrent)?.type === 'CombatZone'">
        <p>Выберите, кого искать в диких землях.</p>
        <div class="world-actions">
          <button class="primary" :disabled="pending || character.currentHealth <= 0" @click="emit('hunt')">Начать охоту</button>
          <button :disabled="pending || (locations.find(x => x.isCurrent)?.victories ?? 0) < (locations.find(x => x.isCurrent)?.bossUnlockVictories ?? 5)" @click="emit('boss')">
            Вызвать босса
          </button>
        </div>
      </template>
      <template v-else><p>Ворота Эверфолла ведут навстречу опасностям и открытиям.</p></template>
    </div>
  </section>
</template>
