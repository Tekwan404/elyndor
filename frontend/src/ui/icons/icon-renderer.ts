/**
 * Icon renderer - composes SVG icons from glyphs, rarity, and modifiers
 * Pure logic layer, no Vue dependencies
 */

import type { IconConfig, Rarity, ModifierName } from './icon.types';
import { getGlyph } from './glyphs';

const rarityColors: Record<Rarity, string> = {
  Common: '#999b87',
  Uncommon: '#5b9d67',
  Rare: '#6fa8df',
  Epic: '#bd78dc',
  Legendary: '#d8bb68',
};

const modifierEffects: Record<ModifierName, { glow: string; fragments?: string }> = {
  none: { glow: 'transparent' },
  fire: { glow: '#ff6b35', fragments: 'M12 4L14 8L12 12L10 8Z M16 10L18 12L16 14L14 12Z' },
  ice: { glow: '#4fc3f7', fragments: 'M12 4V8 M12 16V20 M4 12H8 M16 12H20' },
  lightning: { glow: '#ffd54f', fragments: 'M13 6L9 12H12L10 18L15 10H12L14 6Z' },
  poison: { glow: '#81c784', fragments: 'M8 8Q12 4 16 8 M8 16Q12 20 16 16' },
  holy: { glow: '#fff176', fragments: 'M12 4V10 M9 7H15 M12 14V20' },
  shadow: { glow: '#ba68c8', fragments: 'M8 8Q12 6 16 8 M8 16Q12 18 16 16' },
  arcane: { glow: '#ce93d8', fragments: 'M12 4L14 8L18 8L14 12L16 16L12 12L8 16L10 12L6 8L10 8Z' },
};

export function renderIcon(config: IconConfig): string {
  const { glyph, rarity = 'Common', modifier = 'none', state = 'default' } = config;
  
  const glyphPath = getGlyph(glyph);
  const rarityColor = rarityColors[rarity];
  const modifierEffect = modifierEffects[modifier];
  
  // State overlays
  const stateOverlay = getStateOverlay(state, rarityColor);
  
  // Build SVG
  return `
    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64" width="64" height="64">
      <!-- Background -->
      <rect x="4" y="4" width="56" height="56" rx="8" fill="#171a14" stroke="${rarityColor}" stroke-width="2"/>
      
      <!-- Rarity border glow (subtle) -->
      <rect x="4" y="4" width="56" height="56" rx="8" fill="none" stroke="${rarityColor}" stroke-width="1" opacity="0.3" filter="drop-shadow(0 0 4px ${rarityColor}44)"/>
      
      <!-- Modifier inner glow -->
      ${modifier !== 'none' ? `<circle cx="32" cy="32" r="24" fill="url(#modifierGlow-${modifier})" opacity="0.15"/>` : ''}
      
      <!-- Glyph -->
      <path d="${glyphPath}" fill="#d8bb68" opacity="0.9" transform="translate(8, 8) scale(2)"/>
      <path d="${glyphPath}" fill="#ece3cc" opacity="0.6" transform="translate(9, 9) scale(1.8)"/>
      
      <!-- Modifier fragments -->
      ${modifierEffect.fragments ? `<path d="${modifierEffect.fragments}" fill="${modifierEffect.glow}" opacity="0.6" transform="translate(8, 8) scale(2)"/>` : ''}
      
      <!-- State overlay -->
      ${stateOverlay}
      
      <!-- Definitions -->
      <defs>
        <radialGradient id="modifierGlow-${modifier}" cx="50%" cy="50%" r="50%">
          <stop offset="0%" stop-color="${modifierEffect.glow}" stop-opacity="0.4"/>
          <stop offset="100%" stop-color="${modifierEffect.glow}" stop-opacity="0"/>
        </radialGradient>
      </defs>
    </svg>
  `.trim();
}

function getStateOverlay(state: string, rarityColor: string): string {
  switch (state) {
    case 'selected':
      return `<rect x="2" y="2" width="60" height="60" rx="10" fill="none" stroke="${rarityColor}" stroke-width="3" opacity="0.8"/>`;
    case 'equipped':
      return `<circle cx="56" cy="8" r="6" fill="${rarityColor}"/><path d="M53 8L55 10L58 6" stroke="#171a14" stroke-width="1.5" fill="none"/>`;
    case 'locked':
      return `<rect x="4" y="4" width="56" height="56" rx="8" fill="#0b0d0a" opacity="0.7"/><path d="M28 24V30 M26 30H30 M28 30V34" stroke="#999b87" stroke-width="2" fill="none"/>`;
    case 'disabled':
      return `<rect x="4" y="4" width="56" height="56" rx="8" fill="#0b0d0a" opacity="0.5"/>`;
    case 'new':
      return `<circle cx="56" cy="8" r="5" fill="#d8bb68"/><circle cx="56" cy="8" r="3" fill="#171a14"/>`;
    default:
      return '';
  }
}

export function getRarityColor(rarity: Rarity): string {
  return rarityColors[rarity];
}

export function getModifierGlow(modifier: ModifierName): string {
  return modifierEffects[modifier].glow;
}
