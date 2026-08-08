export type MonsterRank = 'Common' | 'Elite' | 'Boss' | 'DungeonBoss'
export type CombatAction = 'BasicAttack' | 'PowerStrike' | 'Guard'
export type CharacterClass = 'Warrior' | 'Mage' | 'Archer'
export type CharacterStats = {
  strength: number; dexterity: number; intelligence: number; vitality: number
  attackPower: number; armor: number; maxHealth: number
}
export type Character = {
  id: string; name: string; class: CharacterClass; level: number
  experience: number; experienceToNextLevel: number; gold: number; currentHealth: number
  locationId: string; isClassSelected: boolean; stats: CharacterStats
}
export type ClassOption = {
  class: CharacterClass; name: string; description: string
  strength: number; dexterity: number; intelligence: number; vitality: number
}
export type Skill = {
  id: string; class: CharacterClass; name: string; description: string; icon: string
  unlockLevel: number; isUnlocked: boolean; cooldownTurns: number; remainingCooldown: number
}
export type Location = {
  id: string; name: string; description: string; type: 'City' | 'CombatZone'
  recommendedLevelMin: number; recommendedLevelMax: number; isCurrent: boolean; isUnlocked: boolean
  victories: number; bossUnlockVictories: number; bossName: string | null; bossDefeated: boolean
}
export type Item = {
  id: string; name: string; description: string; rarity: 'Common' | 'Uncommon' | 'Rare' | 'Epic'
  slot: string; attackPower: number; armor: number; isEquipped: boolean
}
export type Reward = { experience: number; gold: number; item: Item | null }
export type Encounter = {
  id: string; monsterName: string; monsterDescription: string; monsterRank: MonsterRank
  monsterHealth: number; monsterMaxHealth: number; characterHealth: number; characterMaxHealth: number
  status: 'Active' | 'Won' | 'Lost'; dungeonRunId: string | null; turnNumber: number
  skills: Skill[]; reward?: Reward | null
}
export type CombatResult = {
  damageDealt: number; damageReceived: number; healingReceived: number
  powerStrikeMissed: boolean; encounter: Encounter
}
export type AdminState = {
  characterId: string; characterName: string; class: CharacterClass; level: number; gold: number
  currentHealth: number; maxHealth: number; locationId: string; inventoryCount: number
  wonEncounters: number; activeEncounters: number; isClassSelected: boolean
}
export type Dungeon = {
  id: string; name: string; description: string; recommendedLevel: number; isUnlocked: boolean
  activeRunId: string | null; currentStage: number; totalStages: number
  status: 'Active' | 'Completed' | 'Failed' | null
}
