<script setup lang="ts">
import { computed, nextTick, onMounted, ref } from 'vue'
import { ApiError, api } from './api'
import DungeonScreen from './components/DungeonScreen.vue'
import AdminScreen from './components/AdminScreen.vue'
import ClassSelection from './components/ClassSelection.vue'
import HeroScreen from './components/HeroScreen.vue'
import InventoryScreen from './components/InventoryScreen.vue'
import LocationScreen from './components/LocationScreen.vue'
import WorldScreen from './components/WorldScreen.vue'
import CityScreen from './components/CityScreen.vue'
import { createRequestId } from './requestId'
import type { AdminState, Character, CharacterClass, CharacterSpecialization, ClassOption, CombatAction, CombatEvent, CombatResult, Dungeon, Encounter, Item, Location, RecoveryQuote, ShopItem, Skill, TalentTree } from './types'

type Screen = 'world' | 'location' | 'city' | 'inventory' | 'character' | 'dungeons' | 'admin'
const screen = ref<Screen>('world')
const character = ref<Character | null>(null)
const locations = ref<Location[]>([])
const items = ref<Item[]>([])
const dungeons = ref<Dungeon[]>([])
const classes = ref<ClassOption[]>([])
const skills = ref<Skill[]>([])
const talents = ref<TalentTree | null>(null)
const adminState = ref<AdminState | null>(null)
const adminAvailable = ref(false)
const encounter = ref<Encounter | null>(null)
const combatEvents = ref<CombatEvent[]>([])
const recoveryQuote = ref<RecoveryQuote | null>(null)
const highlightedItemId = ref<string | null>(null)
const shopItems = ref<ShopItem[]>([])
const loading = ref(true)
const pending = ref(false)
const error = ref('')
const combatMessage = ref('Воздух вокруг становится тяжёлым.')
const cityMessage = ref('Бран раскладывает на прилавке свежую партию снаряжения.')

const currentLocation = computed(() => locations.value.find(x => x.isCurrent))
const totalVictories = computed(() => locations.value.reduce((sum, x) => sum + x.victories, 0))
const tutorialSteps = computed(() => [
  { label: 'Выбрать класс', done: !!character.value?.isClassSelected },
  { label: 'Отправиться в боевую локацию', done: currentLocation.value?.type === 'CombatZone' || totalVictories.value > 0 },
  { label: 'Победить 3 монстров', done: totalVictories.value >= 3 },
  { label: 'Вызвать и победить босса', done: locations.value.some(x => x.bossDefeated) },
  { label: 'Открыть подземелье', done: dungeons.value.some(x => x.availability !== 'Locked') },
  { label: 'Получить и надеть предмет', done: items.value.some(x => x.isEquipped) },
])
const nextGoal = computed(() => tutorialSteps.value.find(x => !x.done))
const sliceCompleted = computed(() => tutorialSteps.value.every(x => x.done) && dungeons.value.some(x => x.availability === 'Completed'))

async function loadAll() {
  loading.value = true
  try {
    const [hero, world, inventory, dungeonList, classList, quote] = await Promise.all([api.character(), api.locations(), api.inventory(), api.dungeons(), api.classes(), api.recoveryQuote()])
    character.value = hero; locations.value = world; items.value = inventory; dungeons.value = dungeonList; classes.value = classList
    recoveryQuote.value = quote
    skills.value = await api.skills()
    talents.value = await api.talents()
    try { adminState.value = await api.adminState(); adminAvailable.value = true } catch { adminAvailable.value = false }
  } catch (e) { error.value = message(e) }
  finally { loading.value = false }
}

async function openScreen(next: Screen, preserveScroll = false) {
  error.value = ''
  await perform(async () => {
    if (next === 'inventory' || next === 'character') items.value = await api.inventory()
    if (next === 'dungeons') dungeons.value = await api.dungeons()
    if (next === 'city') { shopItems.value = await api.shop(); recoveryQuote.value = await api.recoveryQuote() }
    if (next === 'admin' && adminAvailable.value) adminState.value = await api.adminState()
    screen.value = next
  })
  if (!preserveScroll) { await nextTick(); window.scrollTo({ top: 0, left: 0, behavior: 'auto' }) }
}

async function selectClass(characterClass: CharacterClass) {
  await perform(async () => { character.value = await api.selectClass(characterClass); skills.value = await api.skills(); talents.value = await api.talents() })
}

async function travel(location: Location) {
  await perform(async () => {
    character.value = await api.travel(location.id); encounter.value = null; await refreshWorld()
    if (location.type === 'City') {
      shopItems.value = await api.shop(); recoveryQuote.value = await api.recoveryQuote(); screen.value = 'city'
    } else screen.value = 'location'
  })
  await nextTick(); window.scrollTo({ top: 0, left: 0, behavior: 'auto' })
}
async function recover() { await perform(async () => { character.value = await api.recover(); recoveryQuote.value = await api.recoveryQuote(); encounter.value = null; combatEvents.value = []; combatMessage.value = 'Вы перевязываете раны и восстанавливаете силы.' }) }
async function hunt() { await perform(async () => { encounter.value = await api.hunt(); combatEvents.value = []; combatMessage.value = `Перед вами появляется: ${encounter.value.monsterName}.` }) }
async function boss() { await perform(async () => { encounter.value = await api.boss(); combatEvents.value = []; combatMessage.value = `${encounter.value.monsterName} принимает ваш вызов.` }) }

async function act(action: CombatAction) {
  if (!encounter.value) return
  await perform(async () => {
    applyCombatResult(await api.act(encounter.value!.id, action))
    await refreshAfterCombat()
  })
}

async function useSkill(skillId: string) {
  if (!encounter.value) return
  await perform(async () => { applyCombatResult(await api.useSkill(encounter.value!.id, skillId)); await refreshAfterCombat() })
}

async function flee() {
  if (!encounter.value || pending.value) return
  if (!window.confirm('Вы точно хотите сбежать? Награда будет потеряна.')) return
  await perform(async () => {
    await api.flee(encounter.value!.id)
    encounter.value = null
    combatEvents.value = []
    combatMessage.value = 'Вы покинули сражение. Награда потеряна.'
    const [hero, world, dungeonList, quote] = await Promise.all([api.character(), api.locations(), api.dungeons(), api.recoveryQuote()])
    character.value = hero
    locations.value = world
    dungeons.value = dungeonList
    recoveryQuote.value = quote
    if (currentLocation.value?.type === 'CombatZone') screen.value = 'location'
    else {
      shopItems.value = await api.shop()
      screen.value = 'city'
    }
  })
  await nextTick()
  window.scrollTo({ top: 0, left: 0, behavior: 'auto' })
}

function applyCombatResult(result: CombatResult) {
  encounter.value = result.encounter
  combatEvents.value.push(...result.events)
  const healing = result.healingReceived > 0 ? ` Восстановлено: ${result.healingReceived}.` : ''
  if (result.encounter.status === 'Won') combatMessage.value = `Последний удар наносит ${result.damageDealt} урона.${healing}`
  else if (result.encounter.status === 'Lost') combatMessage.value = `Вы получаете ${result.damageReceived} урона и падаете.${healing}`
  else if (result.powerStrikeMissed) combatMessage.value = `Атака не попала в цель. Получено урона: ${result.damageReceived}.`
  else combatMessage.value = `Нанесено: ${result.damageDealt}. Получено: ${result.damageReceived}.${healing}`
}

async function refreshAfterCombat() {
  character.value = await api.character()
  recoveryQuote.value = await api.recoveryQuote()
  skills.value = await api.skills()
  talents.value = await api.talents()
  if (encounter.value?.status === 'Won') { items.value = await api.inventory(); await refreshWorld(); dungeons.value = await api.dungeons() }
}

async function nextBattle() { encounter.value = null; combatEvents.value = []; await hunt() }

async function equip(item: Item) { await perform(async () => { character.value = await api.equip(item.id); items.value = await api.inventory() }) }
async function learnTalent(id: string) { await perform(async () => { talents.value = await api.learnTalent(id); character.value = await api.character() }) }
async function selectSpecialization(id: CharacterSpecialization) { await perform(async () => { talents.value = await api.selectSpecialization(id) }) }
async function resetTalents() { await perform(async () => { talents.value = await api.resetTalents(createRequestId()); character.value = await api.character() }) }
async function unequip(item: Item) { await perform(async () => { character.value = await api.unequip(item.id); items.value = await api.inventory(); recoveryQuote.value = await api.recoveryQuote() }) }
async function sell(item: Item) { await perform(async () => { const result = await api.sell(item.id, createRequestId()); items.value = await api.inventory(); character.value = await api.character(); combatMessage.value = `Продано: ${item.name}. Получено ${result.goldChanged} золота.` }) }
async function sellCommon() { await perform(async () => { const result = await api.sellCommon(createRequestId()); items.value = await api.inventory(); character.value = await api.character(); combatMessage.value = `Продано предметов: ${result.itemsAffected}. Получено ${result.goldChanged} золота.` }) }
async function buyShopItem(item: ShopItem) { await perform(async () => { await api.buyShopItem(item.id, createRequestId()); character.value = await api.character(); items.value = await api.inventory(); recoveryQuote.value = await api.recoveryQuote(); cityMessage.value = `${item.name} добавлен в инвентарь.` }) }
async function viewLoot(itemId: string) { highlightedItemId.value = itemId; await openScreen('inventory', true); requestAnimationFrame(() => document.getElementById(`item-${itemId}`)?.scrollIntoView({ behavior: 'smooth', block: 'center' })) }
async function startDungeon(dungeon: Dungeon) {
  await perform(async () => {
    encounter.value = dungeon.activeRunId ? await api.continueDungeon(dungeon.activeRunId) : await api.startDungeon(dungeon.id)
    combatEvents.value = []
    combatMessage.value = `Этап ${dungeon.currentStage || 1}: ${encounter.value.monsterName}.`
  })
}
async function continueDungeon() {
  const runId = encounter.value?.dungeonRunId
  if (!runId) { encounter.value = null; return }
  if (!dungeons.value.some(x => x.activeRunId === runId)) {
    encounter.value = null
    combatMessage.value = 'Корневой склеп покорён.'
    return
  }
  await perform(async () => {
    encounter.value = await api.continueDungeon(runId)
    combatEvents.value = []
    combatMessage.value = `В глубине вас ждёт: ${encounter.value.monsterName}.`
  })
}

async function refreshWorld() { locations.value = await api.locations() }
async function refreshCurrentState() {
  const [hero, world, inventory, dungeonList, quote] = await Promise.all([api.character(), api.locations(), api.inventory(), api.dungeons(), api.recoveryQuote()])
  character.value = hero; locations.value = world; items.value = inventory; dungeons.value = dungeonList; recoveryQuote.value = quote
}
async function refreshAdmin(state: AdminState) {
  adminState.value = state
  character.value = await api.character(); skills.value = await api.skills(); talents.value = await api.talents(); items.value = await api.inventory(); await refreshWorld(); dungeons.value = await api.dungeons()
  encounter.value = null
}
async function adminLevel(level: number) { await perform(async () => refreshAdmin(await api.adminLevel(level))) }
async function adminGold(gold: number) { await perform(async () => refreshAdmin(await api.adminGold(gold))) }
async function adminClass(characterClass: CharacterClass) { await perform(async () => refreshAdmin(await api.adminClass(characterClass))) }
async function adminResetClass() { await perform(async () => refreshAdmin(await api.adminResetClassSelection())) }
async function adminHeal() { await perform(async () => refreshAdmin(await api.adminHeal())) }
async function adminReset() { await perform(async () => refreshAdmin(await api.adminReset())) }
async function perform(action: () => Promise<void>) {
  if (pending.value) return
  pending.value = true; error.value = ''
  try { await action() } catch (e) {
    error.value = message(e)
    if (e instanceof ApiError && e.kind === 'conflict') {
      try { await refreshCurrentState() } catch { /* Keep the last usable state on a temporary failure. */ }
    }
  }
  finally { pending.value = false }
}
function message(value: unknown) {
  if (value instanceof ApiError && value.kind === 'auth') return 'Авторизация истекла. Закройте игру и снова откройте её из Telegram.'
  return value instanceof Error ? value.message : 'Что-то пошло не так.'
}
function goToNextGoal() {
  const index = tutorialSteps.value.findIndex(x => !x.done)
  if (index === 5) void openScreen('inventory')
  else if (index === 4) void openScreen('dungeons')
  else if ((index === 2 || index === 3) && currentLocation.value?.type === 'CombatZone') void openScreen('location')
  else void openScreen('world')
}
onMounted(loadAll)
</script>

<template>
  <div class="game-shell">
    <header class="topbar">
      <h1>Elyndor</h1>
      <div v-if="character" class="currencies"><span>◆ {{ character.gold }}</span><span>Ур. {{ character.level }}</span></div>
    </header>
    <main>
      <div v-if="loading" class="state-message"><div class="loading-rune">✦</div>Врата Элиндора открываются…</div>
      <div v-else-if="error && !character" class="state-message error">{{ error }}<button @click="loadAll">Повторить</button></div>
      <template v-else-if="character">
        <div v-if="error" class="notice error">{{ error }}</div>
        <section v-if="sliceCompleted" class="slice-complete"><b>✦ Вертикальный срез завершён</b><span>Вы покорили первый регион Элиндора. Теперь можно улучшать снаряжение и готовиться к новым землям.</span></section>
        <details v-else class="journey" open>
          <summary><span><small>Что делать дальше?</small><b>{{ nextGoal?.label }}</b></span><button @click.prevent="goToNextGoal">Показать</button></summary>
          <ol><li v-for="step in tutorialSteps" :key="step.label" :class="{ done: step.done }"><i>{{ step.done ? '✓' : '·' }}</i>{{ step.label }}</li></ol>
        </details>
        <WorldScreen v-if="screen === 'world'" :locations="locations" :pending="pending"
          @travel="travel" @enter-city="openScreen('city')" @enter-location="openScreen('location')" />
        <LocationScreen v-else-if="screen === 'location' && currentLocation?.type === 'CombatZone'" :character="character" :location="currentLocation" :encounter="encounter?.dungeonRunId ? null : encounter" :pending="pending" :message="combatMessage" :events="combatEvents" :recovery-quote="recoveryQuote"
          @back="openScreen('world')" @recover="recover" @flee="flee" @hunt="hunt" @boss="boss" @act="act" @skill="useSkill" @next="nextBattle" @continue-dungeon="continueDungeon" @view-loot="viewLoot" />
        <DungeonScreen v-else-if="screen === 'dungeons'" :dungeons="dungeons" :encounter="encounter" :pending="pending" :message="combatMessage" :events="combatEvents"
          @start="startDungeon" @act="act" @skill="useSkill" @recover="recover" @flee="flee" @continue-dungeon="continueDungeon" @view-loot="viewLoot" />
        <InventoryScreen v-else-if="screen === 'inventory'" :items="items" :pending="pending" :highlight-id="highlightedItemId" @equip="equip" @unequip="unequip" @sell="sell" @sell-common="sellCommon" />
        <HeroScreen v-else-if="screen === 'character'" :character="character" :items="items" :skills="skills" :talents="talents" :pending="pending" @learn-talent="learnTalent" @select-specialization="selectSpecialization" @reset-talents="resetTalents" />
        <AdminScreen v-else-if="screen === 'admin' && adminState" :state="adminState" :pending="pending"
          @level="adminLevel" @gold="adminGold" @class="adminClass" @reset-class="adminResetClass" @heal="adminHeal" @reset="adminReset" />
        <CityScreen v-else :character="character" :shop-items="shopItems" :recovery-quote="recoveryQuote" :pending="pending" :message="cityMessage" @recover="recover" @buy="buyShopItem" @leave="openScreen('world')" />
      </template>
    </main>

    <ClassSelection v-if="character && !character.isClassSelected" :classes="classes" :pending="pending" @select="selectClass" />

    <nav :class="{ 'with-admin': adminAvailable }">
      <button :class="{ active: screen === 'world' || screen === 'location' }" @click="openScreen('world')"><b>⌁</b>Мир</button>
      <button :class="{ active: screen === 'dungeons' }" @click="openScreen('dungeons')"><b>⌂</b>Подземелья</button>
      <button :class="{ active: screen === 'inventory' }" @click="openScreen('inventory')"><b>◇</b>Инвентарь</button>
      <button :class="{ active: screen === 'character' }" @click="openScreen('character')"><b>♙</b>Герой</button>
      <button v-if="adminAvailable" :class="{ active: screen === 'admin' }" @click="openScreen('admin')"><b>⚙</b>Проверка</button>
    </nav>
  </div>
</template>
