<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { api } from './api'
import DungeonScreen from './components/DungeonScreen.vue'
import AdminScreen from './components/AdminScreen.vue'
import ClassSelection from './components/ClassSelection.vue'
import HeroScreen from './components/HeroScreen.vue'
import InventoryScreen from './components/InventoryScreen.vue'
import WorldScreen from './components/WorldScreen.vue'
import type { AdminState, Character, CharacterClass, ClassOption, CombatAction, CombatResult, Dungeon, Encounter, Item, Location, Skill } from './types'

type Screen = 'world' | 'city' | 'inventory' | 'character' | 'dungeons' | 'admin'
const screen = ref<Screen>('world')
const character = ref<Character | null>(null)
const locations = ref<Location[]>([])
const items = ref<Item[]>([])
const dungeons = ref<Dungeon[]>([])
const classes = ref<ClassOption[]>([])
const skills = ref<Skill[]>([])
const adminState = ref<AdminState | null>(null)
const adminAvailable = ref(false)
const encounter = ref<Encounter | null>(null)
const loading = ref(true)
const pending = ref(false)
const error = ref('')
const combatMessage = ref('Воздух вокруг становится тяжёлым.')

const currentLocation = computed(() => locations.value.find(x => x.isCurrent))

async function loadAll() {
  loading.value = true
  try {
    const [hero, world, inventory, dungeonList, classList] = await Promise.all([api.character(), api.locations(), api.inventory(), api.dungeons(), api.classes()])
    character.value = hero; locations.value = world; items.value = inventory; dungeons.value = dungeonList; classes.value = classList
    skills.value = await api.skills()
    try { adminState.value = await api.adminState(); adminAvailable.value = true } catch { adminAvailable.value = false }
  } catch (e) { error.value = message(e) }
  finally { loading.value = false }
}

async function openScreen(next: Screen) {
  screen.value = next; error.value = ''
  if (next === 'inventory' || next === 'character') items.value = await api.inventory()
  if (next === 'dungeons') dungeons.value = await api.dungeons()
  if (next === 'admin' && adminAvailable.value) adminState.value = await api.adminState()
}

async function selectClass(characterClass: CharacterClass) {
  await perform(async () => { character.value = await api.selectClass(characterClass); skills.value = await api.skills() })
}

async function travel(location: Location) { await perform(async () => { character.value = await api.travel(location.id); encounter.value = null; await refreshWorld() }) }
async function recover() { await perform(async () => { character.value = await api.recover(); encounter.value = null; combatMessage.value = 'Вы перевязываете раны и восстанавливаете силы.' }) }
async function hunt() { await perform(async () => { encounter.value = await api.hunt(); combatMessage.value = `Перед вами появляется: ${encounter.value.monsterName}.` }) }
async function boss() { await perform(async () => { encounter.value = await api.boss(); combatMessage.value = `${encounter.value.monsterName} принимает ваш вызов.` }) }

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

function applyCombatResult(result: CombatResult) {
  encounter.value = result.encounter
  const healing = result.healingReceived > 0 ? ` Восстановлено: ${result.healingReceived}.` : ''
  if (result.encounter.status === 'Won') combatMessage.value = `Последний удар наносит ${result.damageDealt} урона.${healing}`
  else if (result.encounter.status === 'Lost') combatMessage.value = `Вы получаете ${result.damageReceived} урона и падаете.${healing}`
  else if (result.powerStrikeMissed) combatMessage.value = `Атака не попала в цель. Получено урона: ${result.damageReceived}.`
  else combatMessage.value = `Нанесено: ${result.damageDealt}. Получено: ${result.damageReceived}.${healing}`
}

async function refreshAfterCombat() {
  character.value = await api.character()
  skills.value = await api.skills()
  if (encounter.value?.status === 'Won') { items.value = await api.inventory(); await refreshWorld(); dungeons.value = await api.dungeons() }
}

async function nextBattle() { encounter.value = null; await hunt() }

async function equip(item: Item) { await perform(async () => { character.value = await api.equip(item.id); items.value = await api.inventory() }) }
async function startDungeon(dungeon: Dungeon) {
  await perform(async () => {
    encounter.value = dungeon.activeRunId ? await api.continueDungeon(dungeon.activeRunId) : await api.startDungeon(dungeon.id)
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
    combatMessage.value = `В глубине вас ждёт: ${encounter.value.monsterName}.`
  })
}

async function refreshWorld() { locations.value = await api.locations() }
async function refreshAdmin(state: AdminState) {
  adminState.value = state
  character.value = await api.character(); skills.value = await api.skills(); items.value = await api.inventory(); await refreshWorld(); dungeons.value = await api.dungeons()
  encounter.value = null
}
async function adminLevel(level: number) { await perform(async () => refreshAdmin(await api.adminLevel(level))) }
async function adminGold(gold: number) { await perform(async () => refreshAdmin(await api.adminGold(gold))) }
async function adminClass(characterClass: CharacterClass) { await perform(async () => refreshAdmin(await api.adminClass(characterClass))) }
async function adminResetClass() { await perform(async () => refreshAdmin(await api.adminResetClassSelection())) }
async function adminHeal() { await perform(async () => refreshAdmin(await api.adminHeal())) }
async function adminReset() { await perform(async () => refreshAdmin(await api.adminReset())) }
async function perform(action: () => Promise<void>) {
  pending.value = true; error.value = ''
  try { await action() } catch (e) { error.value = message(e) }
  finally { pending.value = false }
}
function message(value: unknown) { return value instanceof Error ? value.message : 'Что-то пошло не так.' }
onMounted(loadAll)
</script>

<template>
  <div class="game-shell">
    <header class="topbar">
      <div><span class="eyebrow">Хроники мира</span><h1>Elyndor</h1></div>
      <div v-if="character" class="currencies"><span>◆ {{ character.gold }}</span><span>Ур. {{ character.level }}</span></div>
    </header>
    <div v-if="character" class="status-strip">
      <span>{{ currentLocation?.name }}</span><div class="mini-health"><i :style="{ width: character.currentHealth / character.stats.maxHealth * 100 + '%' }"></i></div><span>{{ character.currentHealth }} ОЗ</span>
    </div>

    <main>
      <div v-if="loading" class="state-message"><div class="loading-rune">✦</div>Врата Элиндора открываются…</div>
      <div v-else-if="error && !character" class="state-message error">{{ error }}<button @click="loadAll">Повторить</button></div>
      <template v-else-if="character">
        <div v-if="error" class="notice error">{{ error }}</div>
        <WorldScreen v-if="screen === 'world'" :character="character" :locations="locations" :encounter="encounter?.dungeonRunId ? null : encounter" :pending="pending" :message="combatMessage"
          @travel="travel" @recover="recover" @hunt="hunt" @boss="boss" @act="act" @skill="useSkill" @next="nextBattle" @continue-dungeon="continueDungeon" />
        <DungeonScreen v-else-if="screen === 'dungeons'" :dungeons="dungeons" :encounter="encounter" :pending="pending" :message="combatMessage"
          @start="startDungeon" @act="act" @skill="useSkill" @recover="recover" @continue-dungeon="continueDungeon" />
        <InventoryScreen v-else-if="screen === 'inventory'" :items="items" :pending="pending" @equip="equip" />
        <HeroScreen v-else-if="screen === 'character'" :character="character" :items="items" :skills="skills" />
        <AdminScreen v-else-if="screen === 'admin' && adminState" :state="adminState" :pending="pending"
          @level="adminLevel" @gold="adminGold" @class="adminClass" @reset-class="adminResetClass" @heal="adminHeal" @reset="adminReset" />
        <section v-else class="city-screen"><span class="eyebrow">Рубеж держится</span><h2>Эверфолл</h2><div class="city-scene"><div class="tower">♜</div><p>Из кузницы доносятся удары молота. Под освещёнными фонарями арками охотники обмениваются слухами.</p></div><button class="primary" :disabled="pending" @click="recover">Отдохнуть у Очага путника</button><button @click="openScreen('world')">Выйти через северные ворота</button></section>
      </template>
    </main>

    <ClassSelection v-if="character && !character.isClassSelected" :classes="classes" :pending="pending" @select="selectClass" />

    <nav :class="{ 'with-admin': adminAvailable }">
      <button :class="{ active: screen === 'world' }" @click="openScreen('world')"><b>⌁</b>Мир</button>
      <button :class="{ active: screen === 'dungeons' }" @click="openScreen('dungeons')"><b>⌂</b>Подземелья</button>
      <button :class="{ active: screen === 'city' }" @click="openScreen('city')"><b>♜</b>Город</button>
      <button :class="{ active: screen === 'inventory' }" @click="openScreen('inventory')"><b>◇</b>Инвентарь</button>
      <button :class="{ active: screen === 'character' }" @click="openScreen('character')"><b>♙</b>Герой</button>
      <button v-if="adminAvailable" :class="{ active: screen === 'admin' }" @click="openScreen('admin')"><b>⚙</b>Проверка</button>
    </nav>
  </div>
</template>
