<script setup lang="ts">
import type { Location } from '../types'

defineProps<{ locations: Location[]; pending: boolean }>()
const emit = defineEmits<{
  travel: [location: Location]; enterCity: []; enterLocation: []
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
      <button v-else :disabled="pending" @click="emit('enterLocation')">Войти</button>
    </article>
  </section>
</template>
