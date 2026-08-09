using Elyndor.Application;
using Elyndor.Domain;
using Microsoft.EntityFrameworkCore;

namespace Elyndor.Infrastructure;

public sealed class DevelopmentAdminService(GameDbContext db) : IDevelopmentAdminService
{
    public Task<DevelopmentAdminDto> GetStateAsync(Guid userId, CancellationToken ct) => MapStateAsync(userId, ct);

    public async Task<DevelopmentAdminDto> SetLevelAsync(Guid userId, int level, CancellationToken ct)
    {
        if (level is < 1 or > 100) throw new GameRuleException("Уровень должен быть от 1 до 100.");
        var character = await GetCharacterAsync(userId, ct);
        character.Level = level;
        character.Experience = 0;
        character.CurrentHealth = GameRules.CalculateMaxHealth(character.Stats, character.Level);
        if (character.Class == CharacterClass.Mage) character.CurrentMana = 30 + character.Stats.Intelligence * 5;
        await db.SaveChangesAsync(ct);
        return await MapStateAsync(userId, ct);
    }

    public async Task<DevelopmentAdminDto> SetGoldAsync(Guid userId, long gold, CancellationToken ct)
    {
        if (gold is < 0 or > 1_000_000_000) throw new GameRuleException("Некорректное количество золота.");
        var character = await GetCharacterAsync(userId, ct);
        character.Gold = gold;
        await db.SaveChangesAsync(ct);
        return await MapStateAsync(userId, ct);
    }

    public async Task<DevelopmentAdminDto> SetClassAsync(Guid userId, CharacterClass characterClass, CancellationToken ct)
    {
        if (!Enum.IsDefined(characterClass)) throw new GameRuleException("Неизвестный класс персонажа.");
        var character = await GetCharacterAsync(userId, ct);
        await db.CharacterTalents.Where(x => x.CharacterId == character.Id).ExecuteDeleteAsync(ct);
        character.Specialization = null;
        ClassCatalog.Apply(character, characterClass);
        character.IsClassSelected = true;
        await db.SaveChangesAsync(ct);
        return await MapStateAsync(userId, ct);
    }

    public async Task<DevelopmentAdminDto> ResetClassSelectionAsync(Guid userId, CancellationToken ct)
    {
        var character = await GetCharacterAsync(userId, ct);
        character.IsClassSelected = false;
        await db.SaveChangesAsync(ct);
        return await MapStateAsync(userId, ct);
    }

    public async Task<DevelopmentAdminDto> HealAsync(Guid userId, CancellationToken ct)
    {
        var character = await GetCharacterAsync(userId, ct);
        character.CurrentHealth = GameRules.CalculateMaxHealth(character.Stats, character.Level);
        character.CurrentMana = character.Class == CharacterClass.Mage ? 30 + character.Stats.Intelligence * 5 : 0;
        await db.SaveChangesAsync(ct);
        return await MapStateAsync(userId, ct);
    }

    public async Task<DevelopmentAdminDto> ResetAsync(Guid userId, CancellationToken ct)
    {
        var character = await GetCharacterAsync(userId, ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.EncounterSkillCooldowns.Where(x => x.Encounter.CharacterId == character.Id).ExecuteDeleteAsync(ct);
        await db.Encounters.Where(x => x.CharacterId == character.Id).ExecuteDeleteAsync(ct);
        await db.DungeonRuns.Where(x => x.CharacterId == character.Id).ExecuteDeleteAsync(ct);
        await db.CharacterLocationProgress.Where(x => x.CharacterId == character.Id).ExecuteDeleteAsync(ct);
        await db.ItemInstances.Where(x => x.CharacterId == character.Id).ExecuteDeleteAsync(ct);
        await db.CharacterTalents.Where(x => x.CharacterId == character.Id).ExecuteDeleteAsync(ct);
        character.Specialization = null;
        character.HasUsedFreeTalentReset = false;
        character.Level = 1;
        character.Experience = 0;
        character.Gold = 0;
        character.LocationId = GameDataIds.Everfall;
        character.CurrentHealth = GameRules.CalculateMaxHealth(character.Stats, 1);
        character.CurrentMana = character.Class == CharacterClass.Mage ? 30 + character.Stats.Intelligence * 5 : 0;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return await MapStateAsync(userId, ct);
    }

    private async Task<Character> GetCharacterAsync(Guid userId, CancellationToken ct) =>
        await db.Characters.Include(x => x.Stats).SingleOrDefaultAsync(x => x.UserId == userId, ct)
        ?? throw new GameRuleException("Персонаж не найден.");

    private async Task<DevelopmentAdminDto> MapStateAsync(Guid userId, CancellationToken ct)
    {
        var character = await db.Characters.Include(x => x.Stats).SingleOrDefaultAsync(x => x.UserId == userId, ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var maxHealth = GameRules.CalculateMaxHealth(character.Stats, character.Level);
        return new DevelopmentAdminDto(character.Id, character.Name, character.Class, character.Level,
            character.Gold, character.CurrentHealth, maxHealth, character.LocationId,
            await db.ItemInstances.CountAsync(x => x.CharacterId == character.Id, ct),
            await db.Encounters.CountAsync(x => x.CharacterId == character.Id && x.Status == EncounterStatus.Won, ct),
            await db.Encounters.CountAsync(x => x.CharacterId == character.Id && x.Status == EncounterStatus.Active, ct),
            character.IsClassSelected);
    }
}
