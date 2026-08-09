<script setup lang="ts">
import type { Character, RecoveryQuote, ShopItem } from '../types'
import { slotLabel } from '../localization'

defineProps<{ character: Character; shopItems: ShopItem[]; recoveryQuote: RecoveryQuote | null; pending: boolean; message: string }>()
const emit = defineEmits<{ recover: []; buy: [item: ShopItem]; leave: [] }>()
</script>

<template>
  <section class="city-screen">
    <div class="city-hero">
      <div class="city-sky"><span class="moon">◐</span><span class="citadel">♜</span></div>
      <div class="city-title"><span class="eyebrow">Последний огонь на границе</span><h2>Эверфолл</h2><p>Под защитой древних стен путники чинят доспехи, торгуют трофеями и готовятся к новой охоте.</p></div>
    </div>

    <p v-if="message" class="city-message">{{ message }}</p>

    <article class="npc-card">
      <div class="npc-portrait">Б</div>
      <div><small>Городской торговец</small><h3>Бран Старый Лис</h3><p>«Не всё достойное снаряжение обязано быть найдено в пасти чудовища».</p></div>
    </article>

    <div class="merchant-grid">
      <article v-for="item in shopItems" :key="item.id" class="merchant-item">
        <div class="merchant-icon">{{ item.slot === 'Weapon' ? '⚔' : item.slot === 'Chest' ? '♜' : '♢' }}</div>
        <div class="merchant-copy"><small>{{ slotLabel(item.slot) }}</small><h3>{{ item.name }}</h3><p>{{ item.description }}</p><div class="item-stats"><span>⚔ {{ item.attackPower }}</span><span>◈ {{ item.armor }}</span><span>♥ {{ item.health }}</span></div></div>
        <button :disabled="pending || character.gold < item.price" @click="emit('buy', item)">{{ item.price }} ◆</button>
      </article>
    </div>

    <article class="hearth-service">
      <div class="hearth-icon">✦</div><div><small>Услуга города</small><h3>Очаг путника</h3><p>Восстановит {{ recoveryQuote?.missingHealth ?? 0 }} здоровья. Если вы без монет, хранитель всё равно не оставит вас умирать.</p></div>
      <button class="primary" :disabled="pending || recoveryQuote?.cost === 0" @click="emit('recover')">{{ recoveryQuote?.cost ?? '…' }} ◆</button>
    </article>

    <button class="leave-city" :disabled="pending" @click="emit('leave')">К северным воротам</button>
  </section>
</template>
