<script setup lang="ts">
import type { CombatAction, CombatEvent, Dungeon, Encounter } from '../types'
import CombatPanel from './CombatPanel.vue'

defineProps<{ dungeons: Dungeon[]; encounter: Encounter | null; pending: boolean; message: string; events: CombatEvent[] }>()
const emit = defineEmits<{ start: [dungeon: Dungeon]; act: [action: CombatAction]; skill: [skillId: string]; recover: []; flee: []; continueDungeon: []; viewLoot: [itemId: string] }>()
</script>

<template>
  <section class="dungeon-screen">
    <span class="eyebrow">Под старым миром</span><h2>Подземелья</h2>
    <CombatPanel v-if="encounter?.dungeonRunId" :encounter="encounter" :pending="pending" :message="message" :events="events"
      @act="emit('act', $event)" @skill="emit('skill', $event)" @recover="emit('recover')" @flee="emit('flee')"
      @continue-dungeon="emit('continueDungeon')" @view-loot="emit('viewLoot', $event)" />
    <article v-else v-for="dungeon in dungeons" :key="dungeon.id" class="dungeon-card" :class="{ locked: !dungeon.isUnlocked }">
      <div class="dungeon-gate">⌾</div><small>Рекомендуемый уровень: {{ dungeon.recommendedLevel }}</small><h3>{{ dungeon.name }}</h3><p>{{ dungeon.description }}</p>
      <span class="dungeon-state" :class="dungeon.availability.toLowerCase()">{{ { Locked: 'Не открыто', Available: 'Доступно', Active: 'Начато', Failed: 'Провалено', Completed: 'Завершено' }[dungeon.availability] }}</span>
      <div class="stage-pips"><i v-for="stage in dungeon.totalStages" :key="stage" :class="{ done: stage < dungeon.currentStage, current: stage === dungeon.currentStage }"></i></div>
      <button class="primary" :disabled="pending || !dungeon.isUnlocked" @click="emit('start', dungeon)">{{ dungeon.activeRunId ? 'Продолжить спуск' : dungeon.isUnlocked ? dungeon.availability === 'Completed' ? 'Пройти снова' : 'Войти в подземелье' : dungeon.lockedReason }}</button>
    </article>
  </section>
</template>
