<script setup lang="ts">
import { computed, ref } from 'vue'
import type { TalentTree } from '../types'

const props = defineProps<{ tree: TalentTree; pending: boolean }>()
const emit = defineEmits<{ learn: [id: string] }>()
const branches = computed(() => [...new Set(props.tree.talents.map(x => x.branch))])
const activeBranch = ref('')
const selectedBranch = computed(() => activeBranch.value || branches.value[0] || '')
const talents = computed(() => props.tree.talents.filter(x => x.branch === selectedBranch.value).sort((a, b) => a.tier - b.tier))
const description = computed(() => talents.value[0]?.branchDescription)
</script>

<template>
  <section class="talent-tree">
    <div class="talent-heading"><div><span class="eyebrow">Развитие героя</span><h3>Таланты</h3></div><div class="talent-points"><b>{{ tree.availablePoints }}</b><span>свободно</span></div></div>
    <div class="talent-tabs"><button v-for="branch in branches" :key="branch" :class="{ active: selectedBranch === branch }" @click="activeBranch = branch">{{ branch }}</button></div>
    <p class="branch-description">{{ description }}</p>
    <div class="talent-path">
      <article v-for="talent in talents" :key="talent.id" class="talent-node" :class="[{ learned: talent.rank > 0, available: talent.canLearn }, `tier-${talent.tier}`]">
        <div class="talent-rune">{{ talent.icon }}<span>{{ talent.rank }}/{{ talent.maxRank }}</span></div>
        <div><small>Ступень {{ talent.tier + 1 }}</small><h4>{{ talent.name }}</h4><p>{{ talent.description }}</p><em v-if="talent.lockedReason">{{ talent.lockedReason }}</em></div>
        <button :disabled="pending || !talent.canLearn" @click="emit('learn', talent.id)">+</button>
      </article>
    </div>
    <p class="tree-note">Получено очков: {{ tree.totalPoints }} · вложено: {{ tree.spentPoints }}</p>
  </section>
</template>
