export type MonsterRank = 'Common' | 'Elite' | 'Boss' | 'DungeonBoss'
export type CombatAction = 'BasicAttack' | 'PowerStrike' | 'Guard'
export type CharacterClass = 'Warrior' | 'Mage' | 'Archer'
export type CharacterStats = {
  strength: number; dexterity: number; intelligence: number; vitality: number
  attackPower: number; armor: number; maxHealth: number; maxMana: number; dodgeChanceBasisPoints: number
}
export type Character = {
  id: string; name: string; class: CharacterClass; level: number
  experience: number; experienceToNextLevel: number; gold: number; currentHealth: number; currentMana: number
  locationId: string; isClassSelected: boolean; stats: CharacterStats
}
export type ClassOption = {
  class: CharacterClass; name: string; description: string
  strength: number; dexterity: number; intelligence: number; vitality: number
}
export type Skill = {
  id: string; class: CharacterClass; name: string; description: string; icon: string
  unlockLevel: number; isUnlocked: boolean; cooldownTurns: number; remainingCooldown: number; manaCost: number; lockedReason?: string | null
}
export type Location = {
  id: string; name: string; description: string; type: 'City' | 'CombatZone'
  recommendedLevelMin: number; recommendedLevelMax: number; isCurrent: boolean; isUnlocked: boolean
  victories: number; bossUnlockVictories: number; bossName: string | null; bossDefeated: boolean; lockedReason?: string | null
}
export type Item = {
  id: string; name: string; description: string; rarity: 'Common' | 'Uncommon' | 'Rare' | 'Epic'
  slot: string; attackPower: number; armor: number; health: number; isEquipped: boolean; sellPrice: number
  attackDelta: number; armorDelta: number; healthDelta: number
}
export type Reward = { experience: number; gold: number; item: Item | null }
export type Encounter = {
  id: string; monsterName: string; monsterDescription: string; monsterRank: MonsterRank
  monsterHealth: number; monsterMaxHealth: number; characterHealth: number; characterMaxHealth: number; characterMana: number; characterMaxMana: number
  status: 'Active' | 'Won' | 'Lost'; dungeonRunId: string | null; turnNumber: number
  skills: Skill[]; reward?: Reward | null
}
export type CombatResult = {
  damageDealt: number; damageReceived: number; healingReceived: number
  powerStrikeMissed: boolean; dodged: boolean; encounter: Encounter; events: CombatEvent[]
}
export type TalentNode = { id: string; branch: string; branchDescription: string; name: string; description: string; icon: string; tier: number; column: number; rank: number; maxRank: number; kind: 'Secondary' | 'Damage'; requiredSecondaryPoints: number; canLearn: boolean; lockedReason: string | null }
export type TalentTree = { totalPoints: number; spentPoints: number; secondaryPoints: number; availablePoints: number; talents: TalentNode[] }
export type CombatEvent = { type: 'Action' | 'Damage' | 'IncomingDamage' | 'Miss' | 'Healing' | 'Effect' | 'LevelUp' | 'Reward' | 'Loot' | 'Victory' | 'Defeat'; text: string; value?: number | null }
export type EconomyResult = { gold: number; goldChanged: number; itemsAffected: number; wasAlreadyProcessed: boolean }
export type RecoveryQuote = { missingHealth: number; cost: number; canAfford: boolean }
export type ShopItem = {
  id: string; name: string; description: string; slot: string
  attackPower: number; armor: number; health: number; price: number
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
  availability: 'Locked' | 'Available' | 'Active' | 'Failed' | 'Completed'; lockedReason: string | null
}
