<script setup lang="ts">
import type { Character, Item, Skill } from '../types'
import { classLabel, slotLabel } from '../localization'
import SkillTree from './SkillTree.vue'

defineProps<{ character: Character; items: Item[]; skills: Skill[] }>()
const slots = ['Weapon', 'Helmet', 'Chest', 'Gloves', 'Pants', 'Boots', 'Ring', 'Amulet', 'Artifact']
</script>

<template>
  <section class="hero-screen">
    <div class="hero-sigil"><span>{{ classLabel(character.class)[0] }}</span></div>
    <span class="eyebrow">Уровень {{ character.level }} · {{ classLabel(character.class) }}</span><h2>{{ character.name }}</h2>
    <div class="bar-label"><span>Опыт</span><span>{{ character.experience }} / {{ character.experienceToNextLevel }}</span></div>
    <div class="progress"><i :style="{ width: Math.min(100, character.experience / character.experienceToNextLevel * 100) + '%' }"></i></div>
    <div class="stats"><div><small>Атака</small><b>{{ character.stats.attackPower }}</b></div><div><small>Броня</small><b>{{ character.stats.armor }}</b></div><div><small>Живучесть</small><b>{{ character.stats.vitality }}</b></div><div><small>Здоровье</small><b>{{ character.currentHealth }}/{{ character.stats.maxHealth }}</b></div></div>
    <h3 class="section-title">Экипировка</h3>
    <div class="equipment-grid">
      <div v-for="slot in slots" :key="slot"><small>{{ slotLabel(slot) }}</small><b>{{ items.find(x => x.slot === slot && x.isEquipped)?.name ?? 'Пусто' }}</b></div>
    </div>
    <SkillTree :skills="skills" :level="character.level" />
  </section>
</template>
