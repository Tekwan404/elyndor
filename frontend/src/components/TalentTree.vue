<script setup lang="ts">
import { computed, ref } from 'vue'
import type { CharacterSpecialization, TalentTree } from '../types'

const props = defineProps<{ tree: TalentTree; pending: boolean }>()
const emit = defineEmits<{ learn: [id: string]; selectSpecialization: [id: CharacterSpecialization]; reset: [] }>()
const activeTree = ref<'Base' | 'Specialization'>('Base')
const visibleTalents = computed(() => props.tree.talents.filter(x => x.treeType === activeTree.value &&
  (activeTree.value === 'Base' || x.specialization === props.tree.specialization)))
const tiers = computed(() => [...new Set(visibleTalents.value.map(x => x.tier))].sort((a, b) => a - b))
const talentsAt = (tier: number) => visibleTalents.value.filter(x => x.tier === tier).sort((a, b) => a.column - b.column)
const specializationName = computed(() => props.tree.specializations.find(x => x.id === props.tree.specialization)?.name)
const kindLabel = (kind: string) => kind === 'Keystone' ? 'Keystone' : kind === 'Attribute' ? 'Характеристика' : kind === 'Passive' ? 'Выбор пути' : 'Модификатор навыка'
</script>

<template>
  <section class="talent-tree">
    <div class="talent-heading">
      <div><span class="eyebrow">Развитие героя</span><h3>Древо талантов</h3></div>
      <div class="talent-points"><b>{{ tree.availablePoints }}</b><span>свободно</span></div>
    </div>
    <div class="tree-tabs">
      <button :class="{ active: activeTree === 'Base' }" @click="activeTree = 'Base'">Базовое · {{ tree.basePoints }}</button>
      <button :disabled="!tree.specialization" :class="{ active: activeTree === 'Specialization' }" @click="activeTree = 'Specialization'">{{ specializationName ?? `Специализация · ур. ${tree.specializationUnlockLevel}` }}</button>
    </div>

    <div v-if="!tree.specialization" class="specialization-picker">
      <p>На {{ tree.specializationUnlockLevel }} уровне и после 8 очков в базовом дереве выберите один путь. Сменить его можно только через сброс.</p>
      <article v-for="option in tree.specializations" :key="option.id" class="specialization-card" :class="{ available: option.canSelect }">
        <span>{{ option.icon }}</span><div><h4>{{ option.name }}</h4><p>{{ option.description }}</p><em v-if="option.lockedReason">{{ option.lockedReason }}</em></div>
        <button :disabled="pending || !option.canSelect" @click="emit('selectSpecialization', option.id)">Выбрать</button>
      </article>
    </div>

    <div class="talent-board">
      <div v-for="tier in tiers" :key="tier" class="talent-tier" :class="`tier-${tier}`">
        <div class="tier-label">{{ tier === 0 ? 'Основа' : tier === 3 ? 'Вершина' : `Ступень ${tier + 1}` }}</div>
        <article v-for="talent in talentsAt(tier)" :key="talent.id" class="talent-node"
          :class="[{ learned: talent.rank > 0, available: talent.canLearn, keystone: talent.kind === 'Keystone', exclusive: !!talent.choiceGroup }, `column-${talent.column}`]">
          <div class="talent-rune">{{ talent.icon }}<span>{{ talent.rank }}/{{ talent.maxRank }}</span></div>
          <div class="talent-copy"><small>{{ kindLabel(talent.kind) }}</small><h4>{{ talent.name }}</h4><p>{{ talent.description }}</p><em v-if="talent.lockedReason">{{ talent.lockedReason }}</em></div>
          <button :disabled="pending || !talent.canLearn" @click="emit('learn', talent.id)">+</button>
        </article>
      </div>
    </div>
    <p class="tree-note">Получено: {{ tree.totalPoints }} · вложено: {{ tree.spentPoints }}</p>
    <div class="talent-reset"><div><b>Сброс талантов</b><small>{{ tree.reset.isFree ? 'Первый сброс бесплатный' : `Стоимость: ${tree.reset.cost} золота` }}</small></div><button :disabled="pending || tree.spentPoints === 0 || !tree.reset.canAfford" @click="emit('reset')">Сбросить</button></div>
  </section>
</template>
