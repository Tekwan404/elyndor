<script setup lang="ts">
import { computed } from 'vue'
import type { TalentTree } from '../types'

const props = defineProps<{ tree: TalentTree; pending: boolean }>()
const emit = defineEmits<{ learn: [id: string] }>()
const tiers = computed(() => [...new Set(props.tree.talents.map(x => x.tier))].sort((a, b) => a - b))
const branch = computed(() => props.tree.talents[0])
const talentsAt = (tier: number) => props.tree.talents.filter(x => x.tier === tier).sort((a, b) => a.column - b.column)
</script>

<template>
  <section class="talent-tree">
    <div class="talent-heading">
      <div><span class="eyebrow">Развитие героя</span><h3>Древо талантов</h3></div>
      <div class="talent-points"><b>{{ tree.availablePoints }}</b><span>свободно</span></div>
    </div>
    <p class="branch-description">{{ branch?.branchDescription }}</p>
    <div class="talent-legend">
      <span><i class="secondary-dot"></i> Второстепенные: {{ tree.secondaryPoints }}</span>
      <span><i class="damage-dot"></i> Боевые таланты</span>
    </div>
    <p class="damage-rule">Боевые таланты открываются после прокачки связанных узлов и 6 очков во второстепенных талантах.</p>
    <div class="talent-board">
      <div v-for="tier in tiers" :key="tier" class="talent-tier" :class="`tier-${tier}`">
        <div class="tier-label">{{ tier < 2 ? 'Основа' : tier === 2 ? 'Урон' : 'Вершина' }}</div>
        <article v-for="talent in talentsAt(tier)" :key="talent.id" class="talent-node"
          :class="[{ learned: talent.rank > 0, available: talent.canLearn, damage: talent.kind === 'Damage' }, `column-${talent.column}`]">
          <div class="talent-rune">{{ talent.icon }}<span>{{ talent.rank }}/{{ talent.maxRank }}</span></div>
          <div class="talent-copy">
            <small>{{ talent.kind === 'Damage' ? 'Боевой талант' : 'Второстепенный' }}</small>
            <h4>{{ talent.name }}</h4><p>{{ talent.description }}</p>
            <em v-if="talent.lockedReason">{{ talent.lockedReason }}</em>
          </div>
          <button :disabled="pending || !talent.canLearn" @click="emit('learn', talent.id)">+</button>
        </article>
      </div>
    </div>
    <p class="tree-note">Получено очков: {{ tree.totalPoints }} · вложено: {{ tree.spentPoints }}</p>
  </section>
</template>
