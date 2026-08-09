<script setup lang="ts">
import { computed } from 'vue'
import type { Character, CombatAction, CombatEvent, Encounter, Location, RecoveryQuote } from '../types'
import CombatPanel from './CombatPanel.vue'

const props = defineProps<{
  character: Character
  location: Location
  encounter: Encounter | null
  pending: boolean
  message: string
  events: CombatEvent[]
  recoveryQuote: RecoveryQuote | null
}>()

const emit = defineEmits<{
  back: []
  hunt: []
  boss: []
  recover: []
  flee: []
  act: [action: CombatAction]
  skill: [skillId: string]
  next: []
  continueDungeon: []
  viewLoot: [itemId: string]
}>()

const biome = computed(() => props.location.id.includes('ash') ? 'highlands' : 'forest')
const biomeMark = computed(() => biome.value === 'highlands' ? '♨' : '♧')
const bossProgress = computed(() => Math.min(props.location.victories, props.location.bossUnlockVictories))
const bossAvailable = computed(() => props.location.victories >= props.location.bossUnlockVictories && !props.location.bossDefeated)
const heroHealth = computed(() => props.encounter?.characterHealth ?? props.character.currentHealth)
const heroMaxHealth = computed(() => props.encounter?.characterMaxHealth ?? props.character.stats.maxHealth)
const heroMana = computed(() => props.encounter?.characterMana ?? props.character.currentMana)
const heroMaxMana = computed(() => props.encounter?.characterMaxMana ?? props.character.stats.maxMana)
const experienceProgress = computed(() => Math.min(100, props.character.experience / props.character.experienceToNextLevel * 100))
const effectLabel = (type: Encounter['effects'][number]['type']) => ({
  Bleed: 'Кровотечение', Burn: 'Горение', Stun: 'Оглушение', Regeneration: 'Регенерация',
  DamageBoost: 'Усиление', DeathWard: 'Защита от смерти',
})[type]
</script>

<template>
  <section class="location-screen" :class="[`biome-${biome}`, { 'in-combat': encounter?.status === 'Active' }]">
    <button class="back-link" type="button" @click="emit('back')">← К карте</button>

    <header class="biome-hero">
      <div class="biome-mark">{{ biomeMark }}</div>
      <div class="biome-copy">
        <span class="eyebrow">Текущая локация · уровни {{ location.recommendedLevelMin }}–{{ location.recommendedLevelMax }}</span>
        <h2>{{ location.name }}</h2>
        <p>{{ location.description }}</p>
      </div>
      <div class="biome-status">
        <span>Побед <b>{{ location.victories }}</b></span>
        <span v-if="location.bossDefeated" class="boss-defeated">Босс побеждён</span>
        <span v-else>{{ location.bossName }} · {{ bossProgress }}/{{ location.bossUnlockVictories }}</span>
      </div>
    </header>

    <section class="location-hero-status">
      <div class="location-section-heading">
        <div class="hero-status-mark">♙</div>
        <div><span class="eyebrow">Состояние героя</span><h3>{{ character.name }}</h3></div>
        <span>Ур. {{ character.level }}</span>
      </div>
      <div class="hero-resource">
        <div class="bar-label"><span>Здоровье</span><span>{{ heroHealth }} / {{ heroMaxHealth }}</span></div>
        <div class="health player"><i :style="{ width: heroHealth / heroMaxHealth * 100 + '%' }"></i></div>
      </div>
      <div v-if="heroMaxMana > 0" class="hero-resource">
        <div class="bar-label"><span>Мана</span><span>{{ heroMana }} / {{ heroMaxMana }}</span></div>
        <div class="health mana"><i :style="{ width: heroMana / heroMaxMana * 100 + '%' }"></i></div>
      </div>
      <div class="hero-resource">
        <div class="bar-label"><span>Опыт</span><span>{{ character.experience }} / {{ character.experienceToNextLevel }}</span></div>
        <div class="progress"><i :style="{ width: experienceProgress + '%' }"></i></div>
      </div>
      <div v-if="encounter?.effects.some(x => x.target === 'Character')" class="combat-effects target-effects hero-effects">
        <span v-for="effect in encounter.effects.filter(x => x.target === 'Character')" :key="`${effect.target}-${effect.type}`" :class="effect.type.toLowerCase()">{{ effectLabel(effect.type) }} · {{ effect.stacks }} / {{ effect.remainingTurns }} х.</span>
      </div>
    </section>

    <CombatPanel v-if="encounter" :encounter="encounter" :pending="pending" :message="message" :events="events" hide-character-status show-only-unlocked-skills
      @act="emit('act', $event)" @skill="emit('skill', $event)" @next="emit('next')" @recover="emit('recover')" @flee="emit('flee')"
      @continue-dungeon="emit('continueDungeon')" @view-loot="emit('viewLoot', $event)" />

    <div v-else class="location-actions">
      <div class="location-intro">
        <span class="eyebrow">Исследовать окрестности</span>
        <h3>Выберите действие</h3>
        <p>Отправляйтесь на охоту за обычным противником или бросьте вызов хозяину этих земель.</p>
      </div>

      <div v-if="character.currentHealth < character.stats.maxHealth" class="recovery-warning">
        <div><b>Раны мешают продолжить путь</b><small>Восстановите здоровье перед следующей охотой.</small></div>
        <button :disabled="pending || !recoveryQuote?.canAfford" @click="emit('recover')">Восстановиться · {{ recoveryQuote?.cost ?? '…' }} ◆</button>
        <small v-if="recoveryQuote && !recoveryQuote.canAfford">Недостаточно золота.</small>
      </div>

      <div class="location-action-grid">
        <button class="hunt-action primary" :disabled="pending || character.currentHealth <= 0" @click="emit('hunt')">
          <b>⚔ Начать охоту</b><small>Найти случайного противника</small>
        </button>
        <button class="boss-action" :disabled="pending || !bossAvailable || character.currentHealth <= 0" @click="emit('boss')">
          <b>♛ Вызвать босса</b>
          <small v-if="location.bossDefeated">Босс уже побеждён</small>
          <small v-else-if="!bossAvailable">Нужно побед: {{ bossProgress }}/{{ location.bossUnlockVictories }}</small>
          <small v-else>{{ location.bossName }} ждёт вызова</small>
        </button>
      </div>
    </div>
  </section>
</template>
