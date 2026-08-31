/**
 * Preset icon configurations for items, effects, and skills
 * Data-driven approach: add new items by config only, no manual drawing
 */

import type { IconConfig } from '../icon.types';

export const itemPresets: Record<string, IconConfig> = {
  // Weapons
  'iron-sword': { id: 'iron-sword', glyph: 'sword', rarity: 'Common', category: 'weapon' },
  'steel-sword': { id: 'steel-sword', glyph: 'sword', rarity: 'Uncommon', category: 'weapon' },
  'fire-sword': { id: 'fire-sword', glyph: 'sword', rarity: 'Rare', modifier: 'fire', category: 'weapon' },
  'ice-sword': { id: 'ice-sword', glyph: 'sword', rarity: 'Rare', modifier: 'ice', category: 'weapon' },
  'lightning-sword': { id: 'lightning-sword', glyph: 'sword', rarity: 'Epic', modifier: 'lightning', category: 'weapon' },
  'shadowblade': { id: 'shadowblade', glyph: 'dagger', rarity: 'Epic', modifier: 'shadow', category: 'weapon' },
  'holy-axe': { id: 'holy-axe', glyph: 'axe', rarity: 'Legendary', modifier: 'holy', category: 'weapon' },
  
  'greatsword': { id: 'greatsword', glyph: 'greatsword', rarity: 'Uncommon', category: 'weapon' },
  'dagger': { id: 'dagger', glyph: 'dagger', rarity: 'Common', category: 'weapon' },
  'battle-axe': { id: 'battle-axe', glyph: 'axe', rarity: 'Common', category: 'weapon' },
  'war-bow': { id: 'war-bow', glyph: 'bow', rarity: 'Uncommon', category: 'weapon' },
  'magic-staff': { id: 'magic-staff', glyph: 'staff', rarity: 'Rare', category: 'weapon' },
  
  // Armor
  'iron-helmet': { id: 'iron-helmet', glyph: 'helmet', rarity: 'Common', category: 'armor' },
  'steel-helmet': { id: 'steel-helmet', glyph: 'helmet', rarity: 'Uncommon', category: 'armor' },
  'fire-helmet': { id: 'fire-helmet', glyph: 'helmet', rarity: 'Rare', modifier: 'fire', category: 'armor' },
  
  'iron-armor': { id: 'iron-armor', glyph: 'armor', rarity: 'Common', category: 'armor' },
  'steel-armor': { id: 'steel-armor', glyph: 'armor', rarity: 'Uncommon', category: 'armor' },
  'ice-armor': { id: 'ice-armor', glyph: 'armor', rarity: 'Rare', modifier: 'ice', category: 'armor' },
  
  'leather-boots': { id: 'leather-boots', glyph: 'boots', rarity: 'Common', category: 'armor' },
  'iron-boots': { id: 'iron-boots', glyph: 'boots', rarity: 'Uncommon', category: 'armor' },
  
  // Accessories
  'copper-ring': { id: 'copper-ring', glyph: 'ring', rarity: 'Common', category: 'accessory' },
  'silver-ring': { id: 'silver-ring', glyph: 'ring', rarity: 'Uncommon', category: 'accessory' },
  'gold-ring': { id: 'gold-ring', glyph: 'ring', rarity: 'Rare', category: 'accessory' },
  
  'amulet': { id: 'amulet', glyph: 'amulet', rarity: 'Uncommon', category: 'accessory' },
  'artifact': { id: 'artifact', glyph: 'artifact', rarity: 'Epic', category: 'accessory' },
  
  // Consumables
  'health-potion': { id: 'health-potion', glyph: 'potion', rarity: 'Common', category: 'consumable' },
  'mana-potion': { id: 'mana-potion', glyph: 'potion', rarity: 'Common', modifier: 'arcane', category: 'consumable' },
  'scroll': { id: 'scroll', glyph: 'scroll', rarity: 'Uncommon', category: 'consumable' },
  
  // Materials
  'ore': { id: 'ore', glyph: 'ore', rarity: 'Common', category: 'material' },
  'herb': { id: 'herb', glyph: 'herb', rarity: 'Common', category: 'material' },
  'chest': { id: 'chest', glyph: 'chest', rarity: 'Rare', category: 'material' },
};

export const effectPresets: Record<string, IconConfig> = {
  'burn': { id: 'burn', glyph: 'fire', category: 'effect' },
  'freeze': { id: 'freeze', glyph: 'ice', category: 'effect' },
  'shock': { id: 'shock', glyph: 'lightning', category: 'effect' },
  'poison': { id: 'poison', glyph: 'poison', category: 'effect' },
  'blessing': { id: 'blessing', glyph: 'holy', category: 'effect' },
  'curse': { id: 'curse', glyph: 'shadow', category: 'effect' },
  'regen': { id: 'regen', glyph: 'star', category: 'effect' },
};

export const skillPresets: Record<string, IconConfig> = {
  'fireball': { id: 'fireball', glyph: 'fire', modifier: 'fire', category: 'skill' },
  'ice-shard': { id: 'ice-shard', glyph: 'ice', modifier: 'ice', category: 'skill' },
  'lightning-strike': { id: 'lightning-strike', glyph: 'lightning', modifier: 'lightning', category: 'skill' },
  'poison-cloud': { id: 'poison-cloud', glyph: 'poison', modifier: 'poison', category: 'skill' },
  'holy-light': { id: 'holy-light', glyph: 'holy', modifier: 'holy', category: 'skill' },
  'shadow-step': { id: 'shadow-step', glyph: 'shadow', modifier: 'shadow', category: 'skill' },
  
  'slash': { id: 'slash', glyph: 'sword', category: 'skill' },
  'bash': { id: 'bash', glyph: 'shield', category: 'skill' },
  'heal': { id: 'heal', glyph: 'star', modifier: 'holy', category: 'skill' },
};

export function getIconPreset(id: string): IconConfig | null {
  return itemPresets[id] || effectPresets[id] || skillPresets[id] || null;
}

export function getAllPresets(): IconConfig[] {
  return [
    ...Object.values(itemPresets),
    ...Object.values(effectPresets),
    ...Object.values(skillPresets),
  ];
}
