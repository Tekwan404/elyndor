/**
 * Icon types for Elyndor icon generator
 */

export type Rarity = 'Common' | 'Uncommon' | 'Rare' | 'Epic' | 'Legendary';
export type GlyphName = 
  | 'sword' | 'greatsword' | 'dagger' | 'axe' | 'bow' | 'staff' | 'shield'
  | 'helmet' | 'armor' | 'boots' | 'ring' | 'amulet' | 'artifact'
  | 'potion' | 'scroll' | 'chest' | 'ore' | 'herb'
  | 'fire' | 'ice' | 'lightning' | 'poison' | 'holy' | 'shadow'
  | 'skull' | 'star' | 'lock' | 'key' | 'coin' | 'gem';

export type ModifierName = 'none' | 'fire' | 'ice' | 'lightning' | 'poison' | 'holy' | 'shadow' | 'arcane';
export type IconCategory = 'weapon' | 'armor' | 'accessory' | 'consumable' | 'material' | 'skill' | 'effect' | 'currency';
export type ItemState = 'default' | 'selected' | 'equipped' | 'locked' | 'disabled' | 'new';

export interface IconConfig {
  id: string;
  glyph: GlyphName;
  rarity?: Rarity;
  modifier?: ModifierName;
  category: IconCategory;
  state?: ItemState;
}

export interface GlyphPath {
  name: GlyphName;
  path: string;
  viewBox?: string;
}
