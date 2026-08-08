import type { Character, Item, MonsterRank } from './types'

type CharacterClass = Character['class']
type ItemRarity = Item['rarity']

const classes: Record<CharacterClass, string> = {
  Warrior: 'Воин',
  Mage: 'Маг',
  Archer: 'Лучник',
}

const rarities: Record<ItemRarity, string> = {
  Common: 'Обычный',
  Uncommon: 'Необычный',
  Rare: 'Редкий',
  Epic: 'Эпический',
}

const ranks: Record<MonsterRank, string> = {
  Common: 'Обычный противник',
  Elite: 'Элитный противник',
  Boss: 'Региональный босс',
  DungeonBoss: 'Босс подземелья',
}

const slots: Record<string, string> = {
  Weapon: 'Оружие',
  Helmet: 'Шлем',
  Chest: 'Нагрудник',
  Gloves: 'Перчатки',
  Pants: 'Поножи',
  Boots: 'Сапоги',
  Ring: 'Кольцо',
  Amulet: 'Амулет',
  Artifact: 'Артефакт',
}

export const classLabel = (value: CharacterClass) => classes[value]
export const rarityLabel = (value: ItemRarity) => rarities[value]
export const rankLabel = (value: MonsterRank) => ranks[value]
export const slotLabel = (value: string) => slots[value] ?? value
