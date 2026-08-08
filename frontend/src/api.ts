import type { AdminState, CharacterClass, ClassOption, CombatAction, CombatResult, Character, Dungeon, Encounter, Item, Location, Skill } from './types'

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const headers = new Headers(init?.headers)
  headers.set('Content-Type', 'application/json')
  const initData = window.Telegram?.WebApp?.initData
  if (initData) headers.set('Authorization', `tma ${initData}`)
  const response = await fetch(path, { ...init, headers })
  if (!response.ok) {
    const problem = await response.json().catch(() => null) as { detail?: string } | null
    throw new Error(problem?.detail ?? `Ошибка запроса (${response.status})`)
  }
  return response.json() as Promise<T>
}

export const api = {
  character: () => request<Character>('/api/character'),
  classes: () => request<ClassOption[]>('/api/classes'),
  selectClass: (characterClass: CharacterClass) => request<Character>('/api/character/class', { method: 'POST', body: JSON.stringify({ class: characterClass }) }),
  skills: () => request<Skill[]>('/api/skills'),
  locations: () => request<Location[]>('/api/world/locations'),
  travel: (id: string) => request<Character>(`/api/world/travel/${id}`, { method: 'POST' }),
  recover: () => request<Character>('/api/world/recover', { method: 'POST' }),
  hunt: () => request<Encounter>('/api/combat/hunt', { method: 'POST' }),
  boss: () => request<Encounter>('/api/combat/boss', { method: 'POST' }),
  act: (id: string, action: CombatAction) => request<CombatResult>(`/api/combat/encounters/${id}/actions/${action}`, { method: 'POST' }),
  useSkill: (id: string, skillId: string) => request<CombatResult>(`/api/combat/encounters/${id}/skills/${skillId}`, { method: 'POST' }),
  inventory: () => request<Item[]>('/api/inventory/'),
  equip: (id: string) => request<Character>(`/api/inventory/${id}/equip`, { method: 'POST' }),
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
