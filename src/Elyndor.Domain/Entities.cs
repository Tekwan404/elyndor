namespace Elyndor.Domain;

public sealed class GameUser
{
    public Guid Id { get; set; }
    public long? TelegramUserId { get; set; }
    public required string DisplayName { get; set; }
    public Character? Character { get; set; }
}

public sealed class Character
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public GameUser User { get; set; } = null!;
    public required string Name { get; set; }
    public CharacterClass Class { get; set; }
    public bool IsClassSelected { get; set; }
    public int Level { get; set; } = 1;
    public long Experience { get; set; }
    public long Gold { get; set; }
    public int CurrentHealth { get; set; }
    public int CurrentMana { get; set; }
    public string LocationId { get; set; } = GameDataIds.Everfall;
    public Location Location { get; set; } = null!;
    public CharacterStats Stats { get; set; } = null!;
    public List<ItemInstance> Items { get; set; } = [];
    public List<CharacterLocationProgress> LocationProgress { get; set; } = [];
    public List<CharacterTalent> Talents { get; set; } = [];
    public CharacterSpecialization? Specialization { get; set; }
    public bool HasUsedFreeTalentReset { get; set; }
    public Guid Version { get; set; }
}

public sealed class CharacterTalent
{
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public required string TalentId { get; set; }
    public int Rank { get; set; }
}

public sealed class CharacterStats
{
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public int Intelligence { get; set; }
    public int Vitality { get; set; }
}

public sealed class Location
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public LocationType Type { get; set; }
    public int RecommendedLevelMin { get; set; }
    public int RecommendedLevelMax { get; set; }
    public string? RequiredBossId { get; set; }
    public List<LocationMonster> Monsters { get; set; } = [];
}

public sealed class MonsterTemplate
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public MonsterRank Rank { get; set; }
    public int MaxHealth { get; set; }
    public int Armor { get; set; }
    public int AttackPower { get; set; }
    public int ExperienceReward { get; set; }
    public int MinGoldReward { get; set; }
    public int MaxGoldReward { get; set; }
    public List<LocationMonster> Locations { get; set; } = [];
    public List<LootEntry> LootEntries { get; set; } = [];
}

public sealed class CharacterLocationProgress
{
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public required string LocationId { get; set; }
    public Location Location { get; set; } = null!;
    public int Victories { get; set; }
    public bool BossDefeated { get; set; }
}

public sealed class LocationMonster
{
    public required string LocationId { get; set; }
    public Location Location { get; set; } = null!;
    public required string MonsterTemplateId { get; set; }
    public MonsterTemplate MonsterTemplate { get; set; } = null!;
    public int Weight { get; set; }
}

public sealed class Encounter
{
    public Guid Id { get; set; }
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public required string MonsterTemplateId { get; set; }
    public MonsterTemplate MonsterTemplate { get; set; } = null!;
    public int MonsterHealth { get; set; }
    public int TurnNumber { get; set; } = 1;
    public EncounterStatus Status { get; set; } = EncounterStatus.Active;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid? DungeonRunId { get; set; }
    public DungeonRun? DungeonRun { get; set; }
    public List<EncounterSkillCooldown> SkillCooldowns { get; set; } = [];
    public List<EncounterEffect> Effects { get; set; } = [];
    public Guid Version { get; set; }
}

public sealed class EncounterEffect
{
    public Guid Id { get; set; }
    public Guid EncounterId { get; set; }
    public Encounter Encounter { get; set; } = null!;
    public CombatEffectTarget Target { get; set; }
    public CombatEffectType Type { get; set; }
    public int Stacks { get; set; } = 1;
    public int Potency { get; set; }
    public int RemainingTurns { get; set; }
    public required string SourceTalentId { get; set; }
}

public sealed class SkillTemplate
{
    public required string Id { get; set; }
    public CharacterClass Class { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Icon { get; set; }
    public int UnlockLevel { get; set; }
    public int SortOrder { get; set; }
    public int DamagePercent { get; set; }
    public int ArmorPenetrationPercent { get; set; }
    public int IncomingDamagePercent { get; set; } = 100;
    public int HealingPercent { get; set; }
    public int MissChanceBasisPoints { get; set; }
    public int CooldownTurns { get; set; }
    public int ManaCost { get; set; }
    public List<EncounterSkillCooldown> Cooldowns { get; set; } = [];
}

public sealed class EncounterSkillCooldown
{
    public Guid EncounterId { get; set; }
    public Encounter Encounter { get; set; } = null!;
    public required string SkillTemplateId { get; set; }
    public SkillTemplate SkillTemplate { get; set; } = null!;
    public int AvailableAtTurn { get; set; }
}

public sealed class ItemTemplate
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public ItemType Type { get; set; }
    public EquipmentSlot Slot { get; set; }
    public int BaseAttackPower { get; set; }
    public int BaseArmor { get; set; }
    public int BaseHealth { get; set; }
    public List<ItemInstance> Instances { get; set; } = [];
    public List<LootEntry> LootEntries { get; set; } = [];
}

public sealed class ItemInstance
{
    public Guid Id { get; set; }
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public required string ItemTemplateId { get; set; }
    public ItemTemplate ItemTemplate { get; set; } = null!;
    public ItemRarity Rarity { get; set; }
    public int AttackPower { get; set; }
    public int Armor { get; set; }
    public int Health { get; set; }
    public bool IsEquipped { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class EconomyOperation
{
    public Guid Id { get; set; }
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public Guid RequestId { get; set; }
    public required string Type { get; set; }
    public int ItemsAffected { get; set; }
    public long GoldAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class LootEntry
{
    public int Id { get; set; }
    public required string MonsterTemplateId { get; set; }
    public MonsterTemplate MonsterTemplate { get; set; } = null!;
    public required string ItemTemplateId { get; set; }
    public ItemTemplate ItemTemplate { get; set; } = null!;
    public int ChanceBasisPoints { get; set; }
}

public sealed class DungeonTemplate
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public int RecommendedLevel { get; set; }
    public required string RequiredBossId { get; set; }
    public List<DungeonStage> Stages { get; set; } = [];
}

public sealed class DungeonStage
{
    public required string DungeonTemplateId { get; set; }
    public DungeonTemplate DungeonTemplate { get; set; } = null!;
    public int StageIndex { get; set; }
    public required string Name { get; set; }
    public required string MonsterTemplateId { get; set; }
    public MonsterTemplate MonsterTemplate { get; set; } = null!;
}

public sealed class DungeonRun
{
    public Guid Id { get; set; }
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
    public required string DungeonTemplateId { get; set; }
    public DungeonTemplate DungeonTemplate { get; set; } = null!;
    public int CurrentStageIndex { get; set; }
    public DungeonRunStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<Encounter> Encounters { get; set; } = [];
    public Guid Version { get; set; }
}
