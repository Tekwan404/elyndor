import type { AdminState, CharacterClass, CharacterSpecialization, ClassOption, CombatAction, CombatResult, Character, Dungeon, EconomyResult, Encounter, Item, Location, RecoveryQuote, ShopItem, Skill, TalentTree } from './types'

export class ApiError extends Error {
  constructor(message: string, public readonly status: number, public readonly kind: 'network' | 'auth' | 'conflict' | 'rateLimit' | 'server' | 'request') { super(message) }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const headers = new Headers(init?.headers)
  headers.set('Content-Type', 'application/json')
  const initData = window.Telegram?.WebApp?.initData
  if (initData) headers.set('Authorization', `tma ${initData}`)
  let response: Response
  try { response = await fetch(path, { ...init, headers }) }
  catch { throw new ApiError('Нет соединения. Проверьте интернет и повторите попытку.', 0, 'network') }
  if (!response.ok) {
    const problem = await response.json().catch(() => null) as { detail?: string } | null
    const kind = response.status === 401 ? 'auth' : response.status === 409 ? 'conflict' : response.status === 429 ? 'rateLimit' : response.status >= 500 ? 'server' : 'request'
    const fallback = kind === 'auth' ? 'Сессия Telegram истекла. Перезапустите игру из бота.' : kind === 'server' ? 'Сервер временно недоступен.' : `Ошибка запроса (${response.status})`
    throw new ApiError(problem?.detail ?? fallback, response.status, kind)
  }
  return response.json() as Promise<T>
}

export const api = {
  character: () => request<Character>('/api/character'),
  classes: () => request<ClassOption[]>('/api/classes'),
  selectClass: (characterClass: CharacterClass) => request<Character>('/api/character/class', { method: 'POST', body: JSON.stringify({ class: characterClass }) }),
  skills: () => request<Skill[]>('/api/skills'),
  talents: () => request<TalentTree>('/api/talents'),
  learnTalent: (id: string) => request<TalentTree>(`/api/talents/${id}`, { method: 'POST' }),
  selectSpecialization: (specialization: CharacterSpecialization) => request<TalentTree>('/api/talents/specialization', { method: 'POST', body: JSON.stringify({ specialization }) }),
  resetTalents: (requestId: string) => request<TalentTree>('/api/talents/reset', { method: 'POST', body: JSON.stringify({ requestId }) }),
  locations: () => request<Location[]>('/api/world/locations'),
  travel: (id: string) => request<Character>(`/api/world/travel/${id}`, { method: 'POST' }),
  recover: () => request<Character>('/api/world/recover', { method: 'POST' }),
  recoveryQuote: () => request<RecoveryQuote>('/api/world/recover/quote'),
  hunt: () => request<Encounter>('/api/combat/hunt', { method: 'POST' }),
  boss: () => request<Encounter>('/api/combat/boss', { method: 'POST' }),
  act: (id: string, action: CombatAction) => request<CombatResult>(`/api/combat/encounters/${id}/actions/${action}`, { method: 'POST' }),
  useSkill: (id: string, skillId: string) => request<CombatResult>(`/api/combat/encounters/${id}/skills/${skillId}`, { method: 'POST' }),
  flee: (id: string) => request<Encounter>(`/api/combat/encounters/${id}/flee`, { method: 'POST' }),
  inventory: () => request<Item[]>('/api/inventory/'),
  equip: (id: string) => request<Character>(`/api/inventory/${id}/equip`, { method: 'POST' }),
  unequip: (id: string) => request<Character>(`/api/inventory/${id}/unequip`, { method: 'POST' }),
  sell: (id: string, requestId: string) => request<EconomyResult>('/api/inventory/sell', { method: 'POST', body: JSON.stringify({ requestId, itemIds: [id] }) }),
  sellCommon: (requestId: string) => request<EconomyResult>('/api/inventory/sell-common', { method: 'POST', body: JSON.stringify({ requestId, itemIds: [] }) }),
  shop: () => request<ShopItem[]>('/api/city/shop'),
  buyShopItem: (itemTemplateId: string, requestId: string) => request<EconomyResult>('/api/city/shop/buy', { method: 'POST', body: JSON.stringify({ requestId, itemTemplateId }) }),
  dungeons: () => request<Dungeon[]>('/api/dungeons/'),
  startDungeon: (id: string) => request<Encounter>(`/api/dungeons/${id}/start`, { method: 'POST' }),
  continueDungeon: (runId: string) => request<Encounter>(`/api/dungeons/runs/${runId}/continue`, { method: 'POST' }),
  adminState: () => request<AdminState>('/api/admin/state'),
  adminLevel: (level: number) => request<AdminState>(`/api/admin/level/${level}`, { method: 'POST' }),
  adminGold: (gold: number) => request<AdminState>(`/api/admin/gold/${gold}`, { method: 'POST' }),
  adminClass: (characterClass: CharacterClass) => request<AdminState>(`/api/admin/class/${characterClass}`, { method: 'POST' }),
  adminResetClassSelection: () => request<AdminState>('/api/admin/class-selection/reset', { method: 'POST' }),
  adminHeal: () => request<AdminState>('/api/admin/heal', { method: 'POST' }),
  adminReset: () => request<AdminState>('/api/admin/reset', { method: 'POST' }),
}
