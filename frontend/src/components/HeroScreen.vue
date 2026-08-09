<script setup lang="ts">
import { ref } from 'vue'
import type { Character, CharacterSpecialization, Item, Skill, TalentTree as TalentTreeType } from '../types'
import { classLabel, slotLabel } from '../localization'
import SkillTree from './SkillTree.vue'
import TalentTree from './TalentTree.vue'

defineProps<{ character: Character; items: Item[]; skills: Skill[]; talents: TalentTreeType | null; pending: boolean }>()
const emit = defineEmits<{ learnTalent: [id: string]; selectSpecialization: [id: CharacterSpecialization]; resetTalents: [] }>()
const slots = ['Weapon', 'Helmet', 'Chest', 'Gloves', 'Pants', 'Boots', 'Ring', 'Amulet', 'Artifact']
type HeroTab = 'overview' | 'equipment' | 'talents' | 'skills'
const activeTab = ref<HeroTab>('overview')
const tabs: { id: HeroTab; label: string }[] = [
  { id: 'overview', label: 'Обзор' }, { id: 'equipment', label: 'Экипировка' },
  { id: 'talents', label: 'Таланты' }, { id: 'skills', label: 'Навыки' }
]
</script>

<template>
  <section class="hero-screen">
    <header class="hero-heading"><div class="hero-sigil"><span>{{ classLabel(character.class)[0] }}</span></div><div><span class="eyebrow">Уровень {{ character.level }} · {{ classLabel(character.class) }}</span><h2>{{ character.name }}</h2></div></header>
    <div class="hero-tabs"><button v-for="tab in tabs" :key="tab.id" :class="{ active: activeTab === tab.id }" @click="activeTab = tab.id">{{ tab.label }}</button></div>

    <section v-if="activeTab === 'overview'" class="hero-tab-panel">
      <div class="bar-label"><span>Опыт</span><span>{{ character.experience }} / {{ character.experienceToNextLevel }}</span></div>
      <div class="progress"><i :style="{ width: Math.min(100, character.experience / character.experienceToNextLevel * 100) + '%' }"></i></div>
      <div class="stats"><div><small>Атака</small><b>{{ character.stats.attackPower }}</b></div><div><small>Броня</small><b>{{ character.stats.armor }}</b></div><div><small>Уклонение</small><b>{{ (character.stats.dodgeChanceBasisPoints / 100).toFixed(1) }}%</b></div><div><small>Здоровье</small><b>{{ character.currentHealth }}/{{ character.stats.maxHealth }}</b></div><div><small>Сила</small><b>{{ character.stats.strength }}</b></div><div><small>Ловкость</small><b>{{ character.stats.dexterity }}</b></div><div><small>Интеллект</small><b>{{ character.stats.intelligence }}</b></div><div><small>{{ character.stats.maxMana ? 'Мана' : 'Живучесть' }}</small><b>{{ character.stats.maxMana ? `${character.currentMana}/${character.stats.maxMana}` : character.stats.vitality }}</b></div></div>
    </section>
    <section v-else-if="activeTab === 'equipment'" class="hero-tab-panel"><h3 class="section-title">Экипировка</h3><div class="equipment-grid">
      <div v-for="slot in slots" :key="slot"><small>{{ slotLabel(slot) }}</small><b>{{ items.find(x => x.slot === slot && x.isEquipped)?.name ?? 'Пусто' }}</b></div>
    </div></section>
    <div v-else-if="activeTab === 'talents'" class="hero-tab-panel">
      <TalentTree v-if="talents" :tree="talents" :pending="pending" @learn="emit('learnTalent', $event)" @select-specialization="emit('selectSpecialization', $event)" @reset="emit('resetTalents')" />
      <p v-else class="empty">Таланты загружаются…</p>
    </div>
    <div v-else class="hero-tab-panel"><SkillTree :skills="skills" :level="character.level" /></div>
  </section>
</template>
