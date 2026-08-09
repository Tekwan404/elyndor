using Elyndor.Domain;

namespace Elyndor.Application;

public sealed record CharacterDto(
    Guid Id, string Name, CharacterClass Class, int Level, long Experience,
    long ExperienceToNextLevel, long Gold, int CurrentHealth, int CurrentMana, string LocationId,
    bool IsClassSelected, CharacterStatsDto Stats);

public sealed record ClassOptionDto(
    CharacterClass Class, string Name, string Description,
    int Strength, int Dexterity, int Intelligence, int Vitality);

public sealed record SelectClassRequest(CharacterClass Class);

public sealed record SkillDto(
    string Id, CharacterClass Class, string Name, string Description, string Icon,
    int UnlockLevel, bool IsUnlocked, int CooldownTurns, int RemainingCooldown, int ManaCost, string? LockedReason = null);

public sealed record CharacterStatsDto(
    int Strength, int Dexterity, int Intelligence, int Vitality,
    int AttackPower, int Armor, int MaxHealth, int MaxMana, int DodgeChanceBasisPoints);

public sealed record LocationDto(
    string Id, string Name, string Description, LocationType Type,
    int RecommendedLevelMin, int RecommendedLevelMax, bool IsCurrent, bool IsUnlocked,
    int Victories, int BossUnlockVictories, string? BossName, bool BossDefeated, string? LockedReason = null);

public sealed record EncounterDto(
    Guid Id, string MonsterName, string MonsterDescription, MonsterRank MonsterRank,
    int MonsterHealth, int MonsterMaxHealth, int CharacterHealth, int CharacterMaxHealth, int CharacterMana, int CharacterMaxMana,
    EncounterStatus Status, Guid? DungeonRunId, int TurnNumber,
    IReadOnlyList<SkillDto> Skills, IReadOnlyList<CombatStatusDto> Effects, CombatRewardDto? Reward = null);
public sealed record CombatStatusDto(CombatEffectTarget Target, CombatEffectType Type, int Stacks, int RemainingTurns);

public sealed record CombatRewardDto(int Experience, int Gold, ItemDto? Item);

public sealed record ItemDto(
    Guid Id, string Name, string Description, ItemRarity Rarity, EquipmentSlot Slot,
    int AttackPower, int Armor, int Health, bool IsEquipped, int SellPrice,
    int AttackDelta, int ArmorDelta, int HealthDelta);

public sealed record CombatActionResultDto(
    int DamageDealt, int DamageReceived, int HealingReceived, bool PowerStrikeMissed, bool Dodged,
    EncounterDto Encounter, IReadOnlyList<CombatEventDto> Events);

public sealed record CombatEventDto(CombatEventType Type, string Text, int? Value = null);

public sealed record SellItemsRequest(Guid RequestId, IReadOnlyList<Guid>? ItemIds = null);
public sealed record EconomyResultDto(long Gold, long GoldChanged, int ItemsAffected, bool WasAlreadyProcessed);
public sealed record RecoveryQuoteDto(int MissingHealth, int Cost, bool CanAfford);
public sealed record TalentNodeDto(string Id, string Name, string Description, string Icon,
    TalentTreeType TreeType, CharacterSpecialization? Specialization, TalentKind Kind,
    int Tier, int Column, int Rank, int MaxRank, int RequiredPointsInTree,
    IReadOnlyList<string> RequiredTalentIds, IReadOnlyList<string> RequiredAnyTalentIds,
    string? ChoiceGroup, bool CanLearn, string? LockedReason);
public sealed record SpecializationOptionDto(CharacterSpecialization Id, string Name, string Description,
    string Icon, bool CanSelect, string? LockedReason);
public sealed record TalentResetQuoteDto(bool IsFree, int Cost, bool CanAfford);
public sealed record TalentTreeDto(int TotalPoints, int SpentPoints, int BasePoints, int SpecializationPoints,
    int AvailablePoints, CharacterSpecialization? Specialization, bool CanChooseSpecialization,
    int SpecializationUnlockLevel, IReadOnlyList<SpecializationOptionDto> Specializations,
    TalentResetQuoteDto Reset, IReadOnlyList<TalentNodeDto> Talents);
public sealed record SelectSpecializationRequest(CharacterSpecialization Specialization);
public sealed record ResetTalentsRequest(Guid RequestId);
public sealed record ShopItemDto(
    string Id, string Name, string Description, EquipmentSlot Slot,
    int AttackPower, int Armor, int Health, int Price);
public sealed record BuyShopItemRequest(Guid RequestId, string ItemTemplateId);

public sealed record DungeonDto(
    string Id, string Name, string Description, int RecommendedLevel, bool IsUnlocked,
    Guid? ActiveRunId, int CurrentStage, int TotalStages, DungeonRunStatus? Status,
    DungeonAvailability Availability, string? LockedReason);

public interface IGameService
{
    Task<CharacterDto> GetCharacterAsync(Guid userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClassOptionDto>> GetClassesAsync(CancellationToken cancellationToken);
    Task<CharacterDto> SelectClassAsync(Guid userId, CharacterClass characterClass, CancellationToken cancellationToken);
    Task<IReadOnlyList<SkillDto>> GetSkillsAsync(Guid userId, CancellationToken cancellationToken);
    Task<TalentTreeDto> GetTalentsAsync(Guid userId, CancellationToken cancellationToken);
    Task<TalentTreeDto> LearnTalentAsync(Guid userId, string talentId, CancellationToken cancellationToken);
    Task<TalentTreeDto> SelectSpecializationAsync(Guid userId, CharacterSpecialization specialization, CancellationToken cancellationToken);
    Task<TalentResetQuoteDto> GetTalentResetQuoteAsync(Guid userId, CancellationToken cancellationToken);
    Task<TalentTreeDto> ResetTalentsAsync(Guid userId, ResetTalentsRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<LocationDto>> GetWorldAsync(Guid userId, CancellationToken cancellationToken);
    Task<CharacterDto> TravelAsync(Guid userId, string locationId, CancellationToken cancellationToken);
    Task<CharacterDto> RecoverAsync(Guid userId, CancellationToken cancellationToken);
    Task<RecoveryQuoteDto> GetRecoveryQuoteAsync(Guid userId, CancellationToken cancellationToken);
    Task<EncounterDto> StartHuntAsync(Guid userId, CancellationToken cancellationToken);
    Task<EncounterDto> StartBossAsync(Guid userId, CancellationToken cancellationToken);
    Task<CombatActionResultDto> ActAsync(Guid userId, Guid encounterId, CombatAction action, CancellationToken cancellationToken);
    Task<CombatActionResultDto> UseSkillAsync(Guid userId, Guid encounterId, string skillId, CancellationToken cancellationToken);
    Task<EncounterDto> FleeAsync(Guid userId, Guid encounterId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ItemDto>> GetInventoryAsync(Guid userId, CancellationToken cancellationToken);
    Task<CharacterDto> EquipAsync(Guid userId, Guid itemId, CancellationToken cancellationToken);
    Task<CharacterDto> UnequipAsync(Guid userId, Guid itemId, CancellationToken cancellationToken);
    Task<EconomyResultDto> SellItemsAsync(Guid userId, SellItemsRequest request, bool commonOnly, CancellationToken cancellationToken);
    Task<IReadOnlyList<ShopItemDto>> GetShopAsync(Guid userId, CancellationToken cancellationToken);
    Task<EconomyResultDto> BuyShopItemAsync(Guid userId, BuyShopItemRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<DungeonDto>> GetDungeonsAsync(Guid userId, CancellationToken cancellationToken);
    Task<EncounterDto> StartDungeonAsync(Guid userId, string dungeonId, CancellationToken cancellationToken);
    Task<EncounterDto> ContinueDungeonAsync(Guid userId, Guid runId, CancellationToken cancellationToken);
}

public sealed record DevelopmentAdminDto(
    Guid CharacterId, string CharacterName, CharacterClass Class, int Level, long Gold,
    int CurrentHealth, int MaxHealth, string LocationId, int InventoryCount,
    int WonEncounters, int ActiveEncounters, bool IsClassSelected);

public interface IDevelopmentAdminService
{
    Task<DevelopmentAdminDto> GetStateAsync(Guid userId, CancellationToken cancellationToken);
    Task<DevelopmentAdminDto> SetLevelAsync(Guid userId, int level, CancellationToken cancellationToken);
    Task<DevelopmentAdminDto> SetGoldAsync(Guid userId, long gold, CancellationToken cancellationToken);
    Task<DevelopmentAdminDto> SetClassAsync(Guid userId, CharacterClass characterClass, CancellationToken cancellationToken);
    Task<DevelopmentAdminDto> ResetClassSelectionAsync(Guid userId, CancellationToken cancellationToken);
    Task<DevelopmentAdminDto> HealAsync(Guid userId, CancellationToken cancellationToken);
    Task<DevelopmentAdminDto> ResetAsync(Guid userId, CancellationToken cancellationToken);
}

public interface ICurrentUserAccessor
{
    Guid UserId { get; }
}

public interface IRandomSource
{
    int Next(int minInclusive, int maxExclusive);
}

public sealed class GameRuleException(string message) : Exception(message);
public sealed class GameConflictException(string message) : Exception(message);
