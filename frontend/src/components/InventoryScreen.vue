<script setup lang="ts">
import { computed, ref } from 'vue'
import type { Item } from '../types'
import { rarityLabel, slotLabel } from '../localization'

const props = defineProps<{ items: Item[]; pending: boolean }>()
const emit = defineEmits<{ equip: [item: Item] }>()
const filter = ref('all')
const slots = computed(() => ['all', ...new Set(props.items.map(x => x.slot))])
const visible = computed(() => filter.value === 'all' ? props.items : props.items.filter(x => x.slot === filter.value))
</script>

<template>
  <section class="inventory-screen">
    <span class="eyebrow">Охотничьи трофеи</span><h2>Инвентарь</h2>
    <div class="filters"><button v-for="slot in slots" :key="slot" :class="{ active: filter === slot }" @click="filter = slot">{{ slot === 'all' ? 'Все' : slotLabel(slot) }}</button></div>
    <p v-if="items.length === 0" class="empty">Сумка пуста. Отправляйтесь на охоту за снаряжением.</p>
    <article v-for="item in visible" :key="item.id" class="item" :class="item.rarity.toLowerCase()">
      <div><small>{{ rarityLabel(item.rarity) }} · {{ slotLabel(item.slot) }}</small><h3>{{ item.name }}</h3><p>{{ item.description }}</p>
        <div class="item-stats"><span v-if="item.attackPower">+{{ item.attackPower }} к атаке</span><span v-if="item.armor">+{{ item.armor }} к броне</span></div>
      </div>
      <span v-if="item.isEquipped" class="equipped">Надето</span><button v-else :disabled="pending" @click="emit('equip', item)">Надеть</button>
    </article>
  </section>
</template>
