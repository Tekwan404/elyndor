<script setup lang="ts">
import type { Skill } from '../types'

defineProps<{ skills: Skill[]; level: number }>()
</script>

<template>
  <section class="skill-tree">
    <div class="section-heading"><span class="eyebrow">Путь мастерства</span><h3>Дерево навыков</h3></div>
    <div class="skill-path">
      <article v-for="skill in skills" :key="skill.id" class="skill-node" :class="{ unlocked: skill.isUnlocked, locked: !skill.isUnlocked }">
        <div class="skill-orb">{{ skill.icon }}</div>
        <div><small>{{ skill.isUnlocked ? 'Открыт' : `Откроется на ${skill.unlockLevel} уровне` }}</small><h4>{{ skill.name }}</h4><p>{{ skill.description }}</p><span>Перезарядка: {{ skill.cooldownTurns }} ход.<template v-if="skill.manaCost"> · {{ skill.manaCost }} маны</template></span></div>
      </article>
    </div>
    <p class="tree-note">Текущий уровень: {{ level }}. Навыки открываются автоматически.</p>
  </section>
</template>
