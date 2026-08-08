<script setup lang="ts">
import type { CombatAction, Dungeon, Encounter } from '../types'
import CombatPanel from './CombatPanel.vue'

defineProps<{ dungeons: Dungeon[]; encounter: Encounter | null; pending: boolean; message: string }>()
const emit = defineEmits<{ start: [dungeon: Dungeon]; act: [action: CombatAction]; skill: [skillId: string]; recover: []; continueDungeon: [] }>()
</script>

<template>
  <section class="dungeon-screen">
    <span class="eyebrow">Под старым миром</span><h2>Подземелья</h2>
    <CombatPanel v-if="encounter?.dungeonRunId" :encounter="encounter" :pending="pending" :message="message"
      @act="emit('act', $event)" @skill="emit('skill', $event)" @recover="emit('recover')"
      @continue-dungeon="emit('continueDungeon')" />
    <article v-else v-for="dungeon in dungeons" :key="dungeon.id" class="dungeon-card" :class="{ locked: !dungeon.isUnlocked }">
      <div class="dungeon-gate">⌾</div><small>Рекомендуемый уровень: {{ dungeon.recommendedLevel }}</small><h3>{{ dungeon.name }}</h3><p>{{ dungeon.description }}</p>
      <div class="stage-pips"><i v-for="stage in dungeon.totalStages" :key="stage" :class="{ done: stage < dungeon.currentStage, current: stage === dungeon.currentStage }"></i></div>
      <button class="primary" :disabled="pending || !dungeon.isUnlocked" @click="emit('start', dungeon)">{{ dungeon.activeRunId ? 'Продолжить спуск' : dungeon.isUnlocked ? 'Войти в подземелье' : 'Победите Древнего Мшистого Хребта' }}</button>
    </article>
  </section>
</template>
