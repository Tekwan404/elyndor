<script setup lang="ts">
import type { CombatAction, CombatEvent, Encounter } from '../types'
import { rankLabel, rarityLabel } from '../localization'

defineProps<{ encounter: Encounter; pending: boolean; message: string; events: CombatEvent[]; hideCharacterStatus?: boolean; showOnlyUnlockedSkills?: boolean }>()
const emit = defineEmits<{
  act: [action: CombatAction]; skill: [skillId: string]; continueDungeon: []; next: []; recover: []; flee: []; viewLoot: [itemId: string]
}>()

const effectLabel = (type: Encounter['effects'][number]['type']) => ({
  Bleed: 'Кровотечение', Burn: 'Горение', Stun: 'Оглушение', Regeneration: 'Регенерация',
  DamageBoost: 'Усиление', DeathWard: 'Защита от смерти',
})[type]
</script>

<template>
  <article class="combat-panel" :class="encounter.monsterRank.toLowerCase()">
    <div class="combat-head"><span class="combat-rank">{{ rankLabel(encounter.monsterRank) }}</span><span>Ход {{ encounter.turnNumber }}</span></div>
    <div class="monster-mark">{{ encounter.monsterName.slice(0, 1) }}</div>
    <h3>{{ encounter.monsterName }}</h3>
    <p class="flavor">{{ encounter.monsterDescription }}</p>

    <div class="bar-label"><span>Противник</span><span>{{ encounter.monsterHealth }} / {{ encounter.monsterMaxHealth }}</span></div>
    <div class="health enemy"><i :style="{ width: encounter.monsterHealth / encounter.monsterMaxHealth * 100 + '%' }"></i></div>
    <div v-if="encounter.effects.some(x => x.target === 'Monster')" class="combat-effects target-effects">
      <span v-for="effect in encounter.effects.filter(x => x.target === 'Monster')" :key="`${effect.target}-${effect.type}`" :class="effect.type.toLowerCase()">{{ effectLabel(effect.type) }} · {{ effect.stacks }} / {{ effect.remainingTurns }} х.</span>
    </div>
    <template v-if="!hideCharacterStatus">
      <div class="bar-label"><span>Герой</span><span>{{ encounter.characterHealth }} / {{ encounter.characterMaxHealth }}</span></div>
      <div class="health player"><i :style="{ width: encounter.characterHealth / encounter.characterMaxHealth * 100 + '%' }"></i></div>
      <template v-if="encounter.characterMaxMana > 0"><div class="bar-label"><span>Мана</span><span>{{ encounter.characterMana }} / {{ encounter.characterMaxMana }}</span></div><div class="health mana"><i :style="{ width: encounter.characterMana / encounter.characterMaxMana * 100 + '%' }"></i></div></template>
      <div v-if="encounter.effects.some(x => x.target === 'Character')" class="combat-effects target-effects">
        <span v-for="effect in encounter.effects.filter(x => x.target === 'Character')" :key="`${effect.target}-${effect.type}`" :class="effect.type.toLowerCase()">{{ effectLabel(effect.type) }} · {{ effect.stacks }} / {{ effect.remainingTurns }} х.</span>
      </div>
    </template>

    <div class="combat-journal"><strong>Журнал боя</strong><p v-if="events.length === 0">{{ message }}</p><p v-for="(event, index) in events" :key="index" :class="`event-${event.type.toLowerCase()}`">{{ event.text }}</p></div>
    <div v-if="encounter.status === 'Active'" class="combat-command-panel">
      <span class="eyebrow">Боевые действия</span>
      <div class="combat-actions">
        <button :disabled="pending" @click="emit('act', 'BasicAttack')"><b>⚔</b>Удар<small>Надёжная атака</small></button>
        <button :disabled="pending" @click="emit('act', 'PowerStrike')"><b>✦</b>Натиск<small>Урон ×2 · 25% промах</small></button>
        <button :disabled="pending" @click="emit('act', 'Guard')"><b>◈</b>Защита<small>Входящий урон пополам</small></button>
      </div>
      <div class="skill-actions">
        <button v-for="skill in encounter.skills.filter(x => !showOnlyUnlockedSkills || x.isUnlocked)" :key="skill.id" :disabled="pending || !skill.isUnlocked || skill.remainingCooldown > 0 || skill.manaCost > encounter.characterMana"
          :class="{ locked: !skill.isUnlocked }" @click="emit('skill', skill.id)">
          <b>{{ skill.icon }}</b><span>{{ skill.name }}</span>
          <small v-if="!skill.isUnlocked">{{ skill.lockedReason || `Ур. ${skill.unlockLevel}` }}</small>
          <small v-else-if="skill.remainingCooldown">Через {{ skill.remainingCooldown }} ход.</small>
          <small v-else>{{ skill.cooldownTurns }} ход. · <template v-if="skill.manaCost">{{ skill.manaCost }} маны</template></small>
        </button>
      </div>
      <button class="flee-button" :disabled="pending" @click="emit('flee')">Сбежать из боя</button>
    </div>
    <div v-else-if="encounter.status === 'Won'" class="victory">
      <strong>Победа</strong>
      <span v-if="encounter.reward">+{{ encounter.reward.experience }} опыта · +{{ encounter.reward.gold }} золота</span>
      <span v-if="encounter.reward?.item" :class="`loot ${encounter.reward.item.rarity.toLowerCase()}`">
        Найдено: {{ encounter.reward.item.name }} ({{ rarityLabel(encounter.reward.item.rarity) }})
      </span>
      <button v-if="encounter.reward?.item" @click="emit('viewLoot', encounter.reward.item.id)">Посмотреть предмет</button>
      <button v-if="encounter.dungeonRunId" class="primary" :disabled="pending" @click="emit('continueDungeon')">Спуститься глубже</button>
      <button v-else class="primary next-button" :disabled="pending" @click="emit('next')">Дальше</button>
    </div>
    <div v-else class="defeat"><strong>Поражение</strong><span>Восстановитесь перед следующим боем.</span><button :disabled="pending" @click="emit('recover')">Вернуться в лагерь</button></div>
  </article>
</template>
