<script setup lang="ts">
import { computed, ref } from 'vue'
import type { Item } from '../types'
import { rarityLabel, slotLabel } from '../localization'

const props = defineProps<{ items: Item[]; pending: boolean; highlightId?: string | null }>()
const emit = defineEmits<{ equip: [item: Item]; unequip: [item: Item]; sell: [item: Item]; sellCommon: [] }>()
const filter = ref('all')
const sort = ref<'rarity' | 'power' | 'type'>('rarity')
const rarityOrder = { Common: 0, Uncommon: 1, Rare: 2, Epic: 3 }
const slots = computed(() => ['all', ...new Set(props.items.map(x => x.slot))])
const commonCount = computed(() => props.items.filter(x => x.rarity === 'Common' && !x.isEquipped).length)
const visible = computed(() => {
  const result = (filter.value === 'all' ? props.items : props.items.filter(x => x.slot === filter.value)).slice()
  return result.sort((a, b) => sort.value === 'rarity'
    ? rarityOrder[b.rarity] - rarityOrder[a.rarity]
    : sort.value === 'power'
      ? (b.attackPower + b.armor + b.health) - (a.attackPower + a.armor + a.health)
      : slotLabel(a.slot).localeCompare(slotLabel(b.slot), 'ru'))
})
const delta = (value: number) => value === 0 ? '±0' : value > 0 ? `+${value}` : String(value)
</script>

<template>
  <section class="inventory-screen">
    <div class="screen-heading"><div><span class="eyebrow">Охотничьи трофеи</span><h2>Инвентарь</h2></div><span class="bag-count">{{ items.length }} предметов</span></div>
    <div class="inventory-tools">
      <select v-model="sort" aria-label="Сортировка"><option value="rarity">По редкости</option><option value="power">По силе</option><option value="type">По типу</option></select>
      <button :disabled="pending || commonCount === 0" @click="emit('sellCommon')">Продать обычные · {{ commonCount }}</button>
    </div>
    <div class="filters"><button v-for="slot in slots" :key="slot" :class="{ active: filter === slot }" @click="filter = slot">{{ slot === 'all' ? 'Все' : slotLabel(slot) }}</button></div>
    <p v-if="items.length === 0" class="empty">Сумка пуста. Отправляйтесь на охоту за снаряжением.</p>
    <article v-for="item in visible" :id="`item-${item.id}`" :key="item.id" class="item" :class="[item.rarity.toLowerCase(), { highlighted: highlightId === item.id }]">
      <div class="item-main"><small>{{ rarityLabel(item.rarity) }} · {{ slotLabel(item.slot) }}</small><h3>{{ item.name }}</h3><p>{{ item.description }}</p>
        <div class="item-stats"><span>⚔ {{ item.attackPower }}</span><span>◈ {{ item.armor }}</span><span>♥ {{ item.health }}</span></div>
        <div v-if="!item.isEquipped" class="comparison" title="Изменение характеристик после экипировки">
          <span :class="{ better: item.attackDelta > 0, worse: item.attackDelta < 0 }">Атака {{ delta(item.attackDelta) }}</span>
          <span :class="{ better: item.armorDelta > 0, worse: item.armorDelta < 0 }">Броня {{ delta(item.armorDelta) }}</span>
          <span :class="{ better: item.healthDelta > 0, worse: item.healthDelta < 0 }">Здоровье {{ delta(item.healthDelta) }}</span>
        </div>
      </div>
      <div class="item-actions">
        <span v-if="item.isEquipped" class="equipped">Надето</span>
        <button v-if="item.isEquipped" :disabled="pending" @click="emit('unequip', item)">Снять</button>
        <button v-else class="equip-button" :disabled="pending" @click="emit('equip', item)">Надеть</button>
        <button class="sell-button" :disabled="pending || item.isEquipped" @click="emit('sell', item)">Продать · {{ item.sellPrice }} ◆</button>
      </div>
    </article>
  </section>
</template>
