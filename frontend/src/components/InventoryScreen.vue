<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import type { Item } from '../types'
import { rarityLabel, slotLabel } from '../localization'

const props = defineProps<{ items: Item[]; pending: boolean; highlightId?: string | null }>()
const emit = defineEmits<{ equip: [item: Item]; unequip: [item: Item]; sell: [item: Item]; sellCommon: [] }>()
type ItemFilter = 'all' | 'equipped' | 'weapon' | 'armor' | 'accessories'
const filter = ref<ItemFilter>('all')
const sort = ref<'rarity' | 'power' | 'type'>('rarity')
const expandedId = ref<string | null>(props.highlightId ?? null)
const rarityOrder = { Common: 0, Uncommon: 1, Rare: 2, Epic: 3 }
const armorSlots = new Set(['Helmet', 'Chest', 'Gloves', 'Pants', 'Boots'])
const accessorySlots = new Set(['Ring', 'Amulet', 'Artifact'])
const filters: { id: ItemFilter; label: string }[] = [
  { id: 'all', label: 'Все' }, { id: 'equipped', label: 'Надето' }, { id: 'weapon', label: 'Оружие' },
  { id: 'armor', label: 'Броня' }, { id: 'accessories', label: 'Аксессуары' }
]
const commonCount = computed(() => props.items.filter(x => x.rarity === 'Common' && !x.isEquipped).length)
const matchesFilter = (item: Item) => filter.value === 'all' ||
  (filter.value === 'equipped' && item.isEquipped) ||
  (filter.value === 'weapon' && item.slot === 'Weapon') ||
  (filter.value === 'armor' && armorSlots.has(item.slot)) ||
  (filter.value === 'accessories' && accessorySlots.has(item.slot))
const visible = computed(() => props.items.filter(matchesFilter).slice().sort((a, b) => sort.value === 'rarity'
  ? rarityOrder[b.rarity] - rarityOrder[a.rarity]
  : sort.value === 'power'
    ? (b.attackPower + b.armor + b.health) - (a.attackPower + a.armor + a.health)
    : slotLabel(a.slot).localeCompare(slotLabel(b.slot), 'ru')))
const delta = (value: number) => value === 0 ? '±0' : value > 0 ? `+${value}` : String(value)
const toggle = (id: string) => { expandedId.value = expandedId.value === id ? null : id }
watch(() => props.highlightId, id => { if (id) expandedId.value = id })
</script>

<template>
  <section class="inventory-screen">
    <div class="screen-heading"><div><span class="eyebrow">Охотничьи трофеи</span><h2>Инвентарь</h2></div><span class="bag-count">{{ items.length }} предметов</span></div>
    <div class="inventory-tools">
      <select v-model="sort" aria-label="Сортировка"><option value="rarity">По редкости</option><option value="power">По силе</option><option value="type">По типу</option></select>
      <button :disabled="pending || commonCount === 0" @click="emit('sellCommon')">Продать обычные · {{ commonCount }}</button>
    </div>
    <div class="filters"><button v-for="option in filters" :key="option.id" :class="{ active: filter === option.id }" @click="filter = option.id">{{ option.label }}</button></div>
    <p v-if="items.length === 0" class="empty">Сумка пуста. Отправляйтесь на охоту за снаряжением.</p>
    <p v-else-if="visible.length === 0" class="empty compact-empty">В этой категории пока ничего нет.</p>
    <article v-for="item in visible" :id="`item-${item.id}`" :key="item.id" tabindex="0" class="item inventory-item"
      :class="[item.rarity.toLowerCase(), { highlighted: highlightId === item.id, expanded: expandedId === item.id }]"
      @click="toggle(item.id)" @keydown.enter="toggle(item.id)">
      <div class="item-summary">
        <div class="item-title"><small>{{ rarityLabel(item.rarity) }} · {{ slotLabel(item.slot) }}</small><h3>{{ item.name }}</h3></div>
        <div class="item-stats"><span>⚔ {{ item.attackPower }}</span><span>◈ {{ item.armor }}</span><span>♥ {{ item.health }}</span></div>
        <span v-if="item.isEquipped" class="equipped">Надето</span><span class="expand-mark">{{ expandedId === item.id ? '−' : '+' }}</span>
      </div>
      <div v-if="expandedId === item.id" class="item-details">
        <p>{{ item.description }}</p>
        <div v-if="!item.isEquipped" class="comparison" title="Изменение характеристик после экипировки">
          <span :class="{ better: item.attackDelta > 0, worse: item.attackDelta < 0 }">Атака {{ delta(item.attackDelta) }}</span>
          <span :class="{ better: item.armorDelta > 0, worse: item.armorDelta < 0 }">Броня {{ delta(item.armorDelta) }}</span>
          <span :class="{ better: item.healthDelta > 0, worse: item.healthDelta < 0 }">Здоровье {{ delta(item.healthDelta) }}</span>
        </div>
        <div class="item-actions" @click.stop @keydown.stop>
          <button v-if="item.isEquipped" :disabled="pending" @click="emit('unequip', item)">Снять</button>
          <button v-else class="equip-button" :disabled="pending" @click="emit('equip', item)">Надеть</button>
          <button class="sell-button" :disabled="pending || item.isEquipped" @click="emit('sell', item)">Продать · {{ item.sellPrice }} ◆</button>
        </div>
      </div>
    </article>
  </section>
</template>
