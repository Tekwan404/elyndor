using Elyndor.Application;
using Elyndor.Domain;
using Microsoft.EntityFrameworkCore;

namespace Elyndor.Infrastructure;

public sealed class GameService(GameDbContext db, IRandomSource random) : IGameService
{
    private static readonly string[] ShopItemIds =
        ["rusty-sword", "wooden-staff", "hunter-bow", "patched-jerkin", "old-boots"];
    public async Task<CharacterDto> GetCharacterAsync(Guid userId, CancellationToken ct) =>
        MapCharacter(await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден."));

    public Task<IReadOnlyList<ClassOptionDto>> GetClassesAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ClassOptionDto>>(ClassCatalog.All.Select(x =>
            new ClassOptionDto(x.Class, x.Name, x.Description, x.Strength, x.Dexterity, x.Intelligence, x.Vitality)).ToList());

    public async Task<CharacterDto> SelectClassAsync(Guid userId, CharacterClass characterClass, CancellationToken ct)
    {
        if (!Enum.IsDefined(characterClass)) throw new GameRuleException("Неизвестный класс персонажа.");
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        if (character.IsClassSelected)
            throw new GameConflictException("Класс персонажа уже выбран.");
        ClassCatalog.Apply(character, characterClass);
        character.IsClassSelected = true;
        character.CurrentMana = CalculateStats(character).MaxMana;
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new GameConflictException("Класс уже выбран другим запросом."); }
        return MapCharacter(character);
    }

    public async Task<IReadOnlyList<SkillDto>> GetSkillsAsync(Guid userId, CancellationToken ct)
    {
        var character = await db.Characters.SingleOrDefaultAsync(x => x.UserId == userId, ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        return await db.SkillTemplates.Where(x => x.Class == character.Class).OrderBy(x => x.SortOrder)
            .Select(x => new SkillDto(x.Id, x.Class, x.Name, x.Description, x.Icon, x.UnlockLevel,
                character.IsClassSelected && character.Level >= x.UnlockLevel, x.CooldownTurns, 0, x.ManaCost)).ToListAsync(ct);
    }

    public async Task<TalentTreeDto> GetTalentsAsync(Guid userId, CancellationToken ct)
    {
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        return MapTalents(character);
    }

    public async Task<TalentTreeDto> LearnTalentAsync(Guid userId, string talentId, CancellationToken ct)
    {
        await EnsureNoActiveEncounterAsync(userId, ct);
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var definition = TalentCatalog.All.SingleOrDefault(x => x.Id == talentId)
            ?? throw new GameRuleException("Талант не найден.");
        if (definition.Class != character.Class) throw new GameRuleException("Этот талант принадлежит другому классу.");
        var current = character.Talents.SingleOrDefault(x => x.TalentId == talentId);
        var lockReason = GetTalentLockReason(character, definition, current?.Rank ?? 0);
        if (lockReason is not null) throw new GameRuleException(lockReason);
        if (current is null)
        {
            current = new CharacterTalent { CharacterId = character.Id, TalentId = talentId, Rank = 1 };
            character.Talents.Add(current);
        }
        else current.Rank++;
        var stats = CalculateStats(character);
        character.CurrentHealth = Math.Min(character.CurrentHealth, stats.MaxHealth);
        character.CurrentMana = Math.Min(character.CurrentMana, stats.MaxMana);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException) { throw new GameConflictException("Очки талантов уже изменены другим запросом."); }
        return MapTalents(character);
    }

    public async Task<TalentTreeDto> SelectSpecializationAsync(
        Guid userId, CharacterSpecialization specialization, CancellationToken ct)
    {
        await EnsureNoActiveEncounterAsync(userId, ct);
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        if (character.Specialization is not null) throw new GameConflictException("Специализация уже выбрана. Для смены сбросьте таланты.");
        var definition = TalentCatalog.Specializations.SingleOrDefault(x => x.Id == specialization)
            ?? throw new GameRuleException("Специализация не найдена.");
        if (definition.Class != character.Class) throw new GameRuleException("Эта специализация принадлежит другому классу.");
        var basePoints = PointsInTree(character, TalentTreeType.Base);
        if (character.Level < TalentCatalog.SpecializationUnlockLevel)
            throw new GameRuleException($"Специализация откроется на {TalentCatalog.SpecializationUnlockLevel} уровне.");
        if (basePoints < TalentCatalog.RequiredBasePointsForSpecialization)
            throw new GameRuleException($"Вложите ещё {TalentCatalog.RequiredBasePointsForSpecialization - basePoints} очк. в базовое дерево.");
        character.Specialization = specialization;
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new GameConflictException("Специализация уже выбрана другим запросом."); }
        return MapTalents(character);
    }

    public async Task<TalentResetQuoteDto> GetTalentResetQuoteAsync(Guid userId, CancellationToken ct)
    {
        var character = await db.Characters.AsNoTracking().SingleOrDefaultAsync(x => x.UserId == userId, ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        return MapResetQuote(character);
    }

    public async Task<TalentTreeDto> ResetTalentsAsync(Guid userId, ResetTalentsRequest request, CancellationToken ct)
    {
        if (request.RequestId == Guid.Empty) throw new GameRuleException("Не указан идентификатор операции.");
        await EnsureNoActiveEncounterAsync(userId, ct);
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        if (await db.EconomyOperations.AsNoTracking().AnyAsync(
                x => x.CharacterId == character.Id && x.RequestId == request.RequestId, ct))
            return MapTalents(character);
        if (character.Talents.Count == 0 && character.Specialization is null)
            throw new GameRuleException("Нет изученных талантов для сброса.");
        var quote = MapResetQuote(character);
        if (!quote.CanAfford) throw new GameRuleException($"Для сброса требуется {quote.Cost} золота.");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        if (quote.Cost > 0) character.Gold -= quote.Cost;
        character.HasUsedFreeTalentReset = true;
        character.Specialization = null;
        db.CharacterTalents.RemoveRange(character.Talents);
        character.Talents.Clear();
        var stats = CalculateStats(character);
        character.CurrentHealth = Math.Min(character.CurrentHealth, stats.MaxHealth);
        character.CurrentMana = Math.Min(character.CurrentMana, stats.MaxMana);
        db.EconomyOperations.Add(new EconomyOperation
        {
            Id = Guid.NewGuid(), CharacterId = character.Id, RequestId = request.RequestId,
            Type = "TalentReset", ItemsAffected = 0, GoldAmount = -quote.Cost, CreatedAt = DateTime.UtcNow
        });
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(ct);
            throw new GameConflictException("Сброс талантов уже выполняется. Обновите состояние.");
        }
        return MapTalents(character);
    }

    public async Task<IReadOnlyList<LocationDto>> GetWorldAsync(Guid userId, CancellationToken ct)
    {
        var character = await db.Characters.Include(x => x.LocationProgress)
            .SingleOrDefaultAsync(x => x.UserId == userId, ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var defeatedBosses = await db.Encounters.Where(x => x.CharacterId == character.Id &&
                x.Status == EncounterStatus.Won && x.MonsterTemplate.Rank == MonsterRank.Boss)
            .Select(x => x.MonsterTemplateId).Distinct().ToListAsync(ct);
        var locations = await db.Locations.Include(x => x.Monsters).ThenInclude(x => x.MonsterTemplate)
            .OrderBy(x => x.RecommendedLevelMin).ToListAsync(ct);
        return locations.Select(location =>
        {
            var progress = character.LocationProgress.SingleOrDefault(x => x.LocationId == location.Id);
            var boss = location.Monsters.Select(x => x.MonsterTemplate).SingleOrDefault(x => x.Rank == MonsterRank.Boss);
            var unlocked = location.RequiredBossId is null || defeatedBosses.Contains(location.RequiredBossId);
            return new LocationDto(location.Id, location.Name, location.Description, location.Type,
                location.RecommendedLevelMin, location.RecommendedLevelMax, location.Id == character.LocationId,
                unlocked, progress?.Victories ?? 0, GameRules.BossUnlockVictories, boss?.Name,
                progress?.BossDefeated ?? false, unlocked ? null : "Победите босса предыдущего региона.");
        }).ToList();
    }

    public async Task<CharacterDto> TravelAsync(Guid userId, string locationId, CancellationToken ct)
    {
        await EnsureNoActiveEncounterAsync(userId, ct);
        var location = await db.Locations.SingleOrDefaultAsync(x => x.Id == locationId, ct)
            ?? throw new GameRuleException("Такой локации не существует.");
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        if (location.RequiredBossId is not null && !await HasDefeatedBossAsync(character.Id, location.RequiredBossId, ct))
            throw new GameRuleException("Победите босса предыдущего региона, чтобы открыть эту локацию.");
        character.LocationId = locationId;
        await db.SaveChangesAsync(ct);
        return MapCharacter(character);
    }

    public async Task<CharacterDto> RecoverAsync(Guid userId, CancellationToken ct)
    {
        await EnsureNoActiveEncounterAsync(userId, ct);
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var maxHealth = CalculateStats(character).MaxHealth;
        var cost = Math.Min(character.Gold, GameRules.CalculateRecoveryCost(character.CurrentHealth, maxHealth));
        character.Gold -= cost;
        character.CurrentHealth = maxHealth;
        character.CurrentMana = CalculateStats(character).MaxMana;
        await db.SaveChangesAsync(ct);
        return MapCharacter(character);
    }

    public async Task<RecoveryQuoteDto> GetRecoveryQuoteAsync(Guid userId, CancellationToken ct)
    {
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var maxHealth = CalculateStats(character).MaxHealth;
        var cost = Math.Min(character.Gold, GameRules.CalculateRecoveryCost(character.CurrentHealth, maxHealth));
        return new RecoveryQuoteDto(Math.Max(0, maxHealth - character.CurrentHealth), (int)cost, true);
    }

    public async Task<EncounterDto> StartHuntAsync(Guid userId, CancellationToken ct)
    {
        var character = await GetReadyCharacterAsync(userId, ct);
        var existing = await ActiveEncounterAsync(character.Id, ct);
        if (existing is not null) return await MapEncounterAsync(existing, null, ct);
        var choices = await db.LocationMonsters.Where(x => x.LocationId == character.LocationId &&
                x.MonsterTemplate.Rank != MonsterRank.Boss && x.Weight > 0)
            .OrderBy(x => x.MonsterTemplateId).Include(x => x.MonsterTemplate)
            .ThenInclude(x => x.LootEntries).ThenInclude(x => x.ItemTemplate).ToListAsync(ct);
        if (choices.Count == 0) throw new GameRuleException("Здесь нет противников для охоты.");
        var roll = random.Next(0, choices.Sum(x => x.Weight));
        var selected = choices.First(x => (roll -= x.Weight) < 0).MonsterTemplate;
        return await AddEncounterAsync(character, selected, null, ct);
    }

    public async Task<EncounterDto> StartBossAsync(Guid userId, CancellationToken ct)
    {
        var character = await GetReadyCharacterAsync(userId, ct);
        var existing = await ActiveEncounterAsync(character.Id, ct);
        if (existing is not null) return await MapEncounterAsync(existing, null, ct);
        var progress = await db.CharacterLocationProgress.SingleOrDefaultAsync(
            x => x.CharacterId == character.Id && x.LocationId == character.LocationId, ct);
        if ((progress?.Victories ?? 0) < GameRules.BossUnlockVictories)
            throw new GameRuleException($"Одержите {GameRules.BossUnlockVictories} побед в этой локации, чтобы вызвать босса.");
        var boss = await db.MonsterTemplates.Include(x => x.LootEntries).ThenInclude(x => x.ItemTemplate)
            .Where(x => x.Rank == MonsterRank.Boss &&
                x.Locations.Any(location => location.LocationId == character.LocationId))
            .SingleOrDefaultAsync(ct) ?? throw new GameRuleException("В этой локации нет регионального босса.");
        return await AddEncounterAsync(character, boss, null, ct);
    }

    public async Task<CombatActionResultDto> ActAsync(Guid userId, Guid encounterId, CombatAction action, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var encounter = await LoadCombatEncounterAsync(userId, encounterId, ct);
        var stats = CalculateStats(encounter.Character);
        var missed = action == CombatAction.PowerStrike && random.Next(0, GameRules.BasisPoints) >= 7_500;
        var attackPower = action switch
        {
            CombatAction.BasicAttack => stats.AttackPower,
            CombatAction.PowerStrike => stats.AttackPower * 2,
            CombatAction.Guard => Math.Max(1, stats.AttackPower * 2 / 3),
            _ => throw new GameRuleException("Неизвестное боевое действие.")
        };
        attackPower = ApplyTalentDamageModifiers(encounter, stats, attackPower, action.ToString());
        var previousLevel = encounter.Character.Level;
        var berserkerRisk = action == CombatAction.PowerStrike && HasTalent(encounter.Character, "berserker-5") ? 25 : 0;
        var result = ResolveCombatTurn(encounter, stats, attackPower, encounter.MonsterTemplate.Armor,
            Math.Max(5, (action == CombatAction.Guard ? 50 : 100) + berserkerRisk -
                TalentValue(encounter.Character, TalentModifierType.IncomingDamageReduction, action.ToString())),
            TalentValue(encounter.Character, TalentModifierType.HealingPower, action.ToString()), missed, action.ToString());
        if (encounter.Character.Class == CharacterClass.Mage)
            encounter.Character.CurrentMana = Math.Min(stats.MaxMana,
                encounter.Character.CurrentMana + (action == CombatAction.Guard ? 6 : 3));

        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new GameConflictException("Состояние сражения уже изменено другим запросом.");
        }
        var actionName = action switch { CombatAction.BasicAttack => "Удар", CombatAction.PowerStrike => "Натиск", CombatAction.Guard => "Защита", _ => "Действие" };
        return new CombatActionResultDto(result.DamageDealt, result.DamageReceived, result.HealingReceived,
            missed, result.Dodged, await MapEncounterAsync(encounter, result.Reward, ct),
            BuildCombatEvents(actionName, action == CombatAction.Guard, missed, result, previousLevel, encounter));
    }

    public async Task<CombatActionResultDto> UseSkillAsync(
        Guid userId, Guid encounterId, string skillId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var encounter = await LoadCombatEncounterAsync(userId, encounterId, ct);
        if (!encounter.Character.IsClassSelected)
            throw new GameRuleException("Сначала выберите класс персонажа.");
        var skill = await db.SkillTemplates.SingleOrDefaultAsync(x => x.Id == skillId, ct)
            ?? throw new GameRuleException("Навык не найден.");
        if (skill.Class != encounter.Character.Class)
            throw new GameRuleException("Этот навык принадлежит другому классу.");
        if (encounter.Character.Level < skill.UnlockLevel)
            throw new GameRuleException($"Навык откроется на {skill.UnlockLevel} уровне.");
        var effectiveManaCost = skill.ManaCost + (HasTalent(encounter.Character, "arcanist-5") ? 4 : 0);
        if (encounter.Character.CurrentMana < effectiveManaCost)
            throw new GameRuleException($"Недостаточно маны: требуется {effectiveManaCost}.");
        var cooldown = encounter.SkillCooldowns.SingleOrDefault(x => x.SkillTemplateId == skill.Id);
        if (cooldown is not null && cooldown.AvailableAtTurn > encounter.TurnNumber)
            throw new GameConflictException($"Навык будет доступен через {cooldown.AvailableAtTurn - encounter.TurnNumber} ход.");

        var stats = CalculateStats(encounter.Character);
        var missed = skill.MissChanceBasisPoints > 0 &&
            random.Next(0, GameRules.BasisPoints) < skill.MissChanceBasisPoints;
        var attackPower = Math.Max(1, stats.AttackPower * skill.DamagePercent / 100);
        attackPower = ApplyTalentDamageModifiers(encounter, stats, attackPower, skill.Id);
        var effectiveArmor = encounter.MonsterTemplate.Armor * (100 - skill.ArmorPenetrationPercent) / 100;
        if (cooldown is null)
        {
            cooldown = new EncounterSkillCooldown
            {
                EncounterId = encounter.Id, SkillTemplateId = skill.Id,
                AvailableAtTurn = encounter.TurnNumber + skill.CooldownTurns
            };
            encounter.SkillCooldowns.Add(cooldown);
        }
        else
        {
            cooldown.AvailableAtTurn = encounter.TurnNumber + skill.CooldownTurns;
        }

        var previousLevel = encounter.Character.Level;
        encounter.Character.CurrentMana -= effectiveManaCost;
        encounter.Character.CurrentMana = Math.Min(stats.MaxMana, encounter.Character.CurrentMana +
            TalentValue(encounter.Character, TalentModifierType.ManaRefund, skill.Id));
        var result = ResolveCombatTurn(encounter, stats, attackPower, effectiveArmor,
            Math.Max(5, skill.IncomingDamagePercent - TalentValue(encounter.Character, TalentModifierType.IncomingDamageReduction, skill.Id)),
            skill.HealingPercent + TalentValue(encounter.Character, TalentModifierType.HealingPower, skill.Id), missed, skill.Id);
        var cooldownReduction = TalentValue(encounter.Character, TalentModifierType.CooldownReduction, skill.Id);
        if (cooldownReduction > 0)
            foreach (var other in encounter.SkillCooldowns.Where(x => x.SkillTemplateId != skill.Id))
                other.AvailableAtTurn = Math.Max(encounter.TurnNumber, other.AvailableAtTurn - cooldownReduction);
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new GameConflictException("Состояние сражения уже изменено другим запросом.");
        }
        return new CombatActionResultDto(result.DamageDealt, result.DamageReceived, result.HealingReceived,
            missed, result.Dodged, await MapEncounterAsync(encounter, result.Reward, ct),
            BuildCombatEvents(skill.Name, skill.IncomingDamagePercent < 100, missed, result, previousLevel, encounter));
    }

    public async Task<EncounterDto> FleeAsync(Guid userId, Guid encounterId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var encounter = await LoadCombatEncounterAsync(userId, encounterId, ct);
        var completedAt = DateTime.UtcNow;

        encounter.Status = EncounterStatus.Lost;
        encounter.CompletedAt = completedAt;
        if (encounter.DungeonRun is not null)
        {
            encounter.DungeonRun.Status = DungeonRunStatus.Failed;
            encounter.DungeonRun.CompletedAt = completedAt;
        }

        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new GameConflictException("Состояние сражения уже изменено другим запросом.");
        }

        return await MapEncounterAsync(encounter, null, ct);
    }

    public async Task<IReadOnlyList<ItemDto>> GetInventoryAsync(Guid userId, CancellationToken ct)
    {
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        return character.Items.OrderByDescending(x => x.CreatedAt).Select(x => MapItem(x, character)).ToList();
    }

    public async Task<CharacterDto> EquipAsync(Guid userId, Guid itemId, CancellationToken ct)
    {
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var item = character.Items.SingleOrDefault(x => x.Id == itemId)
            ?? throw new GameRuleException("Этот предмет не принадлежит персонажу.");
        foreach (var equipped in character.Items.Where(x => x.IsEquipped && x.ItemTemplate.Slot == item.ItemTemplate.Slot))
            equipped.IsEquipped = false;
        item.IsEquipped = true;
        character.CurrentHealth = Math.Min(character.CurrentHealth, CalculateStats(character).MaxHealth);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new GameConflictException("Экипировка уже изменена другим запросом."); }
        return MapCharacter(character);
    }

    public async Task<CharacterDto> UnequipAsync(Guid userId, Guid itemId, CancellationToken ct)
    {
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var item = character.Items.SingleOrDefault(x => x.Id == itemId)
            ?? throw new GameRuleException("Этот предмет не принадлежит персонажу.");
        if (!item.IsEquipped) throw new GameConflictException("Предмет уже снят.");
        item.IsEquipped = false;
        character.CurrentHealth = Math.Min(character.CurrentHealth, CalculateStats(character).MaxHealth);
        await db.SaveChangesAsync(ct);
        return MapCharacter(character);
    }

    public async Task<EconomyResultDto> SellItemsAsync(
        Guid userId, SellItemsRequest request, bool commonOnly, CancellationToken ct)
    {
        if (request.RequestId == Guid.Empty) throw new GameRuleException("Не указан идентификатор операции.");
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var completed = await db.EconomyOperations.AsNoTracking().SingleOrDefaultAsync(
            x => x.CharacterId == character.Id && x.RequestId == request.RequestId, ct);
        if (completed is not null)
            return new EconomyResultDto(character.Gold, completed.GoldAmount, completed.ItemsAffected, true);

        var requestedIds = request.ItemIds?.Distinct().ToHashSet() ?? [];
        var items = character.Items.Where(x => commonOnly
                ? x.Rarity == ItemRarity.Common && !x.IsEquipped
                : requestedIds.Contains(x.Id))
            .ToList();
        if (!commonOnly && requestedIds.Count == 0) throw new GameRuleException("Выберите предмет для продажи.");
        if (!commonOnly && items.Count != requestedIds.Count) throw new GameRuleException("Один из предметов не найден.");
        if (items.Any(x => x.IsEquipped)) throw new GameRuleException("Нельзя продать надетое снаряжение.");
        if (items.Count == 0) throw new GameRuleException("Нет обычных предметов для продажи.");

        var gold = items.Sum(x => (long)GameRules.CalculateSellPrice(x.Rarity, x.AttackPower, x.Armor, x.Health));
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        character.Gold += gold;
        db.ItemInstances.RemoveRange(items);
        db.EconomyOperations.Add(new EconomyOperation
        {
            Id = Guid.NewGuid(), CharacterId = character.Id, RequestId = request.RequestId,
            Type = commonOnly ? "SellCommon" : "SellItems", ItemsAffected = items.Count,
            GoldAmount = gold, CreatedAt = DateTime.UtcNow
        });
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(ct);
            throw new GameConflictException("Операция продажи уже выполняется. Обновите инвентарь.");
        }
        return new EconomyResultDto(character.Gold, gold, items.Count, false);
    }

    public async Task<IReadOnlyList<ShopItemDto>> GetShopAsync(Guid userId, CancellationToken ct)
    {
        var character = await db.Characters.AsNoTracking().SingleOrDefaultAsync(x => x.UserId == userId, ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        EnsureCharacterIsInCity(character);
        var items = await db.ItemTemplates.AsNoTracking().Where(x => ShopItemIds.Contains(x.Id))
            .OrderBy(x => x.Slot).ThenBy(x => x.Name).ToListAsync(ct);
        return items.Select(x => new ShopItemDto(x.Id, x.Name, x.Description, x.Slot,
            x.BaseAttackPower, x.BaseArmor, x.BaseHealth,
            GameRules.CalculateShopPrice(x.BaseAttackPower, x.BaseArmor, x.BaseHealth))).ToList();
    }

    public async Task<EconomyResultDto> BuyShopItemAsync(
        Guid userId, BuyShopItemRequest request, CancellationToken ct)
    {
        if (request.RequestId == Guid.Empty) throw new GameRuleException("Не указан идентификатор операции.");
        if (!ShopItemIds.Contains(request.ItemTemplateId)) throw new GameRuleException("Торговец не продаёт этот предмет.");
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        EnsureCharacterIsInCity(character);
        var completed = await db.EconomyOperations.AsNoTracking().SingleOrDefaultAsync(
            x => x.CharacterId == character.Id && x.RequestId == request.RequestId, ct);
        if (completed is not null)
            return new EconomyResultDto(character.Gold, completed.GoldAmount, completed.ItemsAffected, true);

        var template = await db.ItemTemplates.SingleAsync(x => x.Id == request.ItemTemplateId, ct);
        var price = GameRules.CalculateShopPrice(template.BaseAttackPower, template.BaseArmor, template.BaseHealth);
        if (character.Gold < price) throw new GameRuleException($"Для покупки нужно {price} золота.");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        character.Gold -= price;
        db.ItemInstances.Add(new ItemInstance
        {
            Id = Guid.NewGuid(), CharacterId = character.Id, ItemTemplateId = template.Id,
            ItemTemplate = template, Rarity = ItemRarity.Common,
            AttackPower = template.BaseAttackPower, Armor = template.BaseArmor, Health = template.BaseHealth,
            CreatedAt = DateTime.UtcNow
        });
        db.EconomyOperations.Add(new EconomyOperation
        {
            Id = Guid.NewGuid(), CharacterId = character.Id, RequestId = request.RequestId,
            Type = "ShopPurchase", ItemsAffected = 1, GoldAmount = -price, CreatedAt = DateTime.UtcNow
        });
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(ct);
            throw new GameConflictException("Покупка уже выполняется. Обновите состояние города.");
        }
        return new EconomyResultDto(character.Gold, -price, 1, false);
    }

    public async Task<IReadOnlyList<DungeonDto>> GetDungeonsAsync(Guid userId, CancellationToken ct)
    {
        var character = await db.Characters.SingleOrDefaultAsync(x => x.UserId == userId, ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        var templates = await db.DungeonTemplates.Include(x => x.Stages).ToListAsync(ct);
        var runs = await db.DungeonRuns.Where(x => x.CharacterId == character.Id)
            .OrderByDescending(x => x.StartedAt).ToListAsync(ct);
        var defeated = await db.Encounters.Where(x => x.CharacterId == character.Id && x.Status == EncounterStatus.Won)
            .Select(x => x.MonsterTemplateId).Distinct().ToListAsync(ct);
        return templates.Select(x =>
        {
            var unlocked = defeated.Contains(x.RequiredBossId);
            var run = runs.FirstOrDefault(r => r.DungeonTemplateId == x.Id);
            var activeRun = runs.FirstOrDefault(r => r.DungeonTemplateId == x.Id && r.Status == DungeonRunStatus.Active);
            var availability = !unlocked ? DungeonAvailability.Locked : activeRun is not null ? DungeonAvailability.Active : run?.Status switch
            {
                DungeonRunStatus.Completed => DungeonAvailability.Completed,
                DungeonRunStatus.Failed => DungeonAvailability.Failed,
                _ => DungeonAvailability.Available
            };
            return new DungeonDto(x.Id, x.Name, x.Description, x.RecommendedLevel, unlocked,
                activeRun?.Id, activeRun?.CurrentStageIndex ?? run?.CurrentStageIndex ?? 0, x.Stages.Count, run?.Status,
                availability, unlocked ? null : "Победите регионального босса Эйрвуда.");
        }).ToList();
    }

    public async Task<EncounterDto> StartDungeonAsync(Guid userId, string dungeonId, CancellationToken ct)
    {
        var character = await GetReadyCharacterAsync(userId, ct);
        if (await ActiveEncounterAsync(character.Id, ct) is not null)
            throw new GameConflictException("Сначала завершите текущее сражение.");
        var dungeon = await db.DungeonTemplates.Include(x => x.Stages).ThenInclude(x => x.MonsterTemplate)
            .ThenInclude(x => x.LootEntries).ThenInclude(x => x.ItemTemplate)
            .SingleOrDefaultAsync(x => x.Id == dungeonId, ct) ?? throw new GameRuleException("Подземелье не найдено.");
        if (!await HasDefeatedBossAsync(character.Id, dungeon.RequiredBossId, ct))
            throw new GameRuleException("Победите регионального босса Эйрвуда, чтобы открыть это подземелье.");
        var existingRun = await db.DungeonRuns.SingleOrDefaultAsync(
            x => x.CharacterId == character.Id && x.DungeonTemplateId == dungeonId && x.Status == DungeonRunStatus.Active, ct);
        if (existingRun is not null) return await ContinueDungeonAsync(userId, existingRun.Id, ct);
        var run = new DungeonRun
        {
            Id = Guid.NewGuid(), CharacterId = character.Id, DungeonTemplateId = dungeon.Id,
            DungeonTemplate = dungeon, CurrentStageIndex = 1, Status = DungeonRunStatus.Active, StartedAt = DateTime.UtcNow
        };
        db.DungeonRuns.Add(run);
        return await AddEncounterAsync(character, dungeon.Stages.OrderBy(x => x.StageIndex).First().MonsterTemplate, run, ct);
    }

    public async Task<EncounterDto> ContinueDungeonAsync(Guid userId, Guid runId, CancellationToken ct)
    {
        var run = await db.DungeonRuns.Include(x => x.Character).ThenInclude(x => x.Stats)
            .Include(x => x.Character).ThenInclude(x => x.Items).ThenInclude(x => x.ItemTemplate)
            .Include(x => x.Character).ThenInclude(x => x.Talents)
            .Include(x => x.Character).ThenInclude(x => x.Talents)
            .Include(x => x.DungeonTemplate).ThenInclude(x => x.Stages).ThenInclude(x => x.MonsterTemplate)
            .ThenInclude(x => x.LootEntries).ThenInclude(x => x.ItemTemplate)
            .Include(x => x.Encounters).ThenInclude(x => x.MonsterTemplate)
            .Include(x => x.Encounters).ThenInclude(x => x.SkillCooldowns)
            .Include(x => x.Encounters).ThenInclude(x => x.Effects)
            .SingleOrDefaultAsync(x => x.Id == runId && x.Character.UserId == userId, ct)
            ?? throw new GameRuleException("Прохождение подземелья не найдено.");
        if (run.Status != DungeonRunStatus.Active) throw new GameConflictException("Это прохождение подземелья уже завершено.");
        var active = run.Encounters.SingleOrDefault(x => x.Status == EncounterStatus.Active);
        if (active is not null) return await MapEncounterAsync(active, null, ct);
        var previous = run.Encounters.OrderByDescending(x => x.CreatedAt).FirstOrDefault();
        if (previous?.Status != EncounterStatus.Won) throw new GameConflictException("Предыдущее сражение в подземелье не завершилось победой.");
        run.CurrentStageIndex++;
        var stage = run.DungeonTemplate.Stages.SingleOrDefault(x => x.StageIndex == run.CurrentStageIndex)
            ?? throw new GameConflictException("В подземелье больше нет этапов.");
        return await AddEncounterAsync(run.Character, stage.MonsterTemplate, run, ct);
    }

    private CombatRewardDto CompleteVictory(Encounter encounter)
    {
        encounter.Status = EncounterStatus.Won;
        encounter.CompletedAt = DateTime.UtcNow;
        var gold = random.Next(encounter.MonsterTemplate.MinGoldReward, encounter.MonsterTemplate.MaxGoldReward + 1);
        encounter.Character.Gold += gold;
        var previousMaxHealth = CalculateStats(encounter.Character).MaxHealth;
        GameRules.ApplyExperience(encounter.Character, encounter.MonsterTemplate.ExperienceReward);
        var newMaxHealth = CalculateStats(encounter.Character).MaxHealth;
        encounter.Character.CurrentHealth = Math.Min(newMaxHealth,
            encounter.Character.CurrentHealth + Math.Max(0, newMaxHealth - previousMaxHealth));
        if (encounter.DungeonRun is null)
        {
            var progress = encounter.Character.LocationProgress.SingleOrDefault(x => x.LocationId == encounter.Character.LocationId);
            if (progress is null)
            {
                progress = new CharacterLocationProgress { CharacterId = encounter.CharacterId, LocationId = encounter.Character.LocationId };
                encounter.Character.LocationProgress.Add(progress);
            }
            if (encounter.MonsterTemplate.Rank == MonsterRank.Boss) progress.BossDefeated = true;
            else progress.Victories++;
        }
        else if (encounter.DungeonRun.CurrentStageIndex == encounter.DungeonRun.DungeonTemplate.Stages.Count)
        {
            encounter.DungeonRun.Status = DungeonRunStatus.Completed;
            encounter.DungeonRun.CompletedAt = DateTime.UtcNow;
        }
        var item = RollLoot(encounter);
        return new CombatRewardDto(encounter.MonsterTemplate.ExperienceReward, gold, item is null ? null : MapItem(item));
    }

    private ItemInstance? RollLoot(Encounter encounter)
    {
        var candidates = encounter.MonsterTemplate.LootEntries
            .Where(x => random.Next(0, GameRules.BasisPoints) < x.ChanceBasisPoints).ToList();
        if (candidates.Count == 0) return null;
        var entry = candidates[random.Next(0, candidates.Count)];
        var rarity = RollRarity(encounter.MonsterTemplate.Rank);
        var multiplier = rarity switch { ItemRarity.Common => 1, ItemRarity.Uncommon => 2, ItemRarity.Rare => 3, ItemRarity.Epic => 5, _ => 1 };
        var item = new ItemInstance
        {
            Id = Guid.NewGuid(), CharacterId = encounter.CharacterId, ItemTemplateId = entry.ItemTemplateId,
            ItemTemplate = entry.ItemTemplate, Rarity = rarity, AttackPower = entry.ItemTemplate.BaseAttackPower * multiplier,
            Armor = entry.ItemTemplate.BaseArmor * multiplier,
            Health = entry.ItemTemplate.BaseHealth * multiplier, CreatedAt = DateTime.UtcNow
        };
        db.ItemInstances.Add(item);
        return item;
    }

    private ItemRarity RollRarity(MonsterRank rank)
    {
        var roll = random.Next(0, GameRules.BasisPoints);
        return rank switch
        {
            MonsterRank.DungeonBoss when roll < 3_000 => ItemRarity.Epic,
            MonsterRank.DungeonBoss when roll < 8_000 => ItemRarity.Rare,
            MonsterRank.DungeonBoss => ItemRarity.Uncommon,
            MonsterRank.Boss when roll < 1_500 => ItemRarity.Epic,
            MonsterRank.Boss when roll < 6_000 => ItemRarity.Rare,
            MonsterRank.Boss => ItemRarity.Uncommon,
            MonsterRank.Elite when roll < 1_500 => ItemRarity.Rare,
            MonsterRank.Elite when roll < 6_000 => ItemRarity.Uncommon,
            MonsterRank.Common when roll < 300 => ItemRarity.Rare,
            MonsterRank.Common when roll < 2_500 => ItemRarity.Uncommon,
            _ => ItemRarity.Common
        };
    }

    private async Task<Encounter> LoadCombatEncounterAsync(Guid userId, Guid encounterId, CancellationToken ct)
    {
        var encounter = await db.Encounters
            .Include(x => x.MonsterTemplate).ThenInclude(x => x.LootEntries).ThenInclude(x => x.ItemTemplate)
            .Include(x => x.Character).ThenInclude(x => x.Stats)
            .Include(x => x.Character).ThenInclude(x => x.Items).ThenInclude(x => x.ItemTemplate)
            .Include(x => x.Character).ThenInclude(x => x.LocationProgress)
            .Include(x => x.Character).ThenInclude(x => x.Talents)
            .Include(x => x.DungeonRun).ThenInclude(x => x!.DungeonTemplate).ThenInclude(x => x.Stages)
            .Include(x => x.SkillCooldowns)
            .Include(x => x.Effects)
            .SingleOrDefaultAsync(x => x.Id == encounterId && x.Character.UserId == userId, ct)
            ?? throw new GameRuleException("Сражение не найдено.");
        if (encounter.Status != EncounterStatus.Active)
            throw new GameConflictException("Это сражение уже завершено.");
        return encounter;
    }

    private (int DamageDealt, int DamageReceived, int HealingReceived, bool Dodged, CombatRewardDto? Reward) ResolveCombatTurn(
        Encounter encounter, CharacterStatsDto stats, int attackPower, int effectiveArmor,
        int incomingDamagePercent, int healingPercent, bool missed, string actionId)
    {
        TickMonsterDamageEffects(encounter);
        if (encounter.MonsterHealth == 0)
        {
            encounter.TurnNumber++;
            return (0, 0, 0, false, CompleteVictory(encounter));
        }
        var damageBoost = encounter.Effects.FirstOrDefault(x => x.Target == CombatEffectTarget.Character &&
            x.Type == CombatEffectType.DamageBoost && x.RemainingTurns > 0);
        if (damageBoost is not null)
        {
            attackPower = attackPower * (100 + damageBoost.Potency) / 100;
            damageBoost.RemainingTurns = 0;
        }
        var dealt = missed ? 0 : GameRules.CalculateDamage(attackPower, effectiveArmor);
        encounter.MonsterHealth = Math.Max(0, encounter.MonsterHealth - dealt);
        var beforeHealing = encounter.Character.CurrentHealth;
        if (!missed && healingPercent > 0)
            encounter.Character.CurrentHealth = Math.Min(stats.MaxHealth,
                encounter.Character.CurrentHealth + stats.MaxHealth * healingPercent / 100);
        var healing = encounter.Character.CurrentHealth - beforeHealing;
        if (!missed) ApplyTalentEffects(encounter, actionId, attackPower);
        var received = 0;
        var dodged = false;
        CombatRewardDto? reward = null;
        if (encounter.MonsterHealth == 0)
        {
            reward = CompleteVictory(encounter);
        }
        else
        {
            var stunned = encounter.Effects.FirstOrDefault(x => x.Target == CombatEffectTarget.Monster &&
                x.Type == CombatEffectType.Stun && x.RemainingTurns > 0);
            if (stunned is not null) stunned.RemainingTurns = 0;
            dodged = stats.DodgeChanceBasisPoints > 0 &&
                random.Next(0, GameRules.BasisPoints) >= GameRules.BasisPoints - stats.DodgeChanceBasisPoints;
            if (!dodged && stunned is null)
            {
                received = GameRules.CalculateDamage(encounter.MonsterTemplate.AttackPower, stats.Armor);
                received = Math.Max(1, received * incomingDamagePercent / 100);
                var remaining = encounter.Character.CurrentHealth - received;
                if (remaining <= 0 && TalentValue(encounter.Character, TalentModifierType.PreventLethalDamage) > 0 &&
                    !encounter.Effects.Any(x => x.Type == CombatEffectType.DeathWard))
                {
                    encounter.Character.CurrentHealth = 1;
                    var deathWard = new EncounterEffect { Id = Guid.NewGuid(), EncounterId = encounter.Id,
                        Target = CombatEffectTarget.Character, Type = CombatEffectType.DeathWard, Stacks = 1,
                        Potency = 0, RemainingTurns = 0, SourceTalentId = "death-ward-consumed" };
                    encounter.Effects.Add(deathWard);
                    db.EncounterEffects.Add(deathWard);
                    AddOrRefreshEffect(encounter, CombatEffectTarget.Character, CombatEffectType.Regeneration, 1, 5, 2, "death-ward");
                }
                else encounter.Character.CurrentHealth = Math.Max(0, remaining);
            }
            if (dodged)
            {
                var regeneration = TalentValue(encounter.Character, TalentModifierType.OnDodgeRegeneration);
                if (regeneration > 0) AddOrRefreshEffect(encounter, CombatEffectTarget.Character,
                    CombatEffectType.Regeneration, 1, regeneration, 2, "dodge-regeneration");
                var boost = TalentValue(encounter.Character, TalentModifierType.OnDodgeDamage);
                if (boost > 0) AddOrRefreshEffect(encounter, CombatEffectTarget.Character,
                    CombatEffectType.DamageBoost, 1, boost, 1, "dodge-damage");
            }
            healing += TickRegeneration(encounter, stats.MaxHealth);
            if (encounter.Character.CurrentHealth == 0)
            {
                encounter.Status = EncounterStatus.Lost;
                encounter.CompletedAt = DateTime.UtcNow;
                if (encounter.DungeonRun is not null) encounter.DungeonRun.Status = DungeonRunStatus.Failed;
            }
        }
        encounter.TurnNumber++;
        return (dealt, received, healing, dodged, reward);
    }

    private void ApplyTalentEffects(Encounter encounter, string actionId, int attackPower)
    {
        var character = encounter.Character;
        var statusPower = 100 + TalentValue(character, TalentModifierType.StatusPower);
        var durationBonus = TalentValue(character, TalentModifierType.StatusDuration);
        var maxStacks = 3 + TalentValue(character, TalentModifierType.MaxStatusStacks);
        var bleed = TalentValue(character, TalentModifierType.ApplyBleed, actionId);
        if (bleed > 0)
            AddOrRefreshEffect(encounter, CombatEffectTarget.Monster, CombatEffectType.Bleed, maxStacks,
                Math.Max(1, attackPower * bleed * statusPower / 10_000), 3 + durationBonus, "talent-bleed");
        var burn = TalentValue(character, TalentModifierType.ApplyBurn, actionId);
        if (burn > 0)
            AddOrRefreshEffect(encounter, CombatEffectTarget.Monster, CombatEffectType.Burn, 4,
                Math.Max(1, attackPower * burn * statusPower / 10_000), 2 + durationBonus, "talent-burn");
        var stunChance = TalentValue(character, TalentModifierType.StunChance, actionId);
        if (encounter.MonsterTemplate.Rank is MonsterRank.Boss or MonsterRank.DungeonBoss) stunChance /= 2;
        if (stunChance > 0 && random.Next(0, GameRules.BasisPoints) < Math.Min(GameRules.BasisPoints, stunChance))
            AddOrRefreshEffect(encounter, CombatEffectTarget.Monster, CombatEffectType.Stun, 1, 0, 1, "talent-stun");
        var regeneration = TalentValue(character, TalentModifierType.Regeneration, actionId);
        if (regeneration > 0 && TalentValue(character, TalentModifierType.DisableRegeneration) == 0)
            AddOrRefreshEffect(encounter, CombatEffectTarget.Character, CombatEffectType.Regeneration, 1,
                regeneration, 2, "talent-regeneration");
        var actionBoost = TalentValue(character, TalentModifierType.OnDodgeDamage, actionId);
        if (actionBoost > 0)
            AddOrRefreshEffect(encounter, CombatEffectTarget.Character, CombatEffectType.DamageBoost, 1,
                actionBoost, 1, "action-damage-boost");
    }

    private static int ApplyTalentDamageModifiers(
        Encounter encounter, CharacterStatsDto stats, int attackPower, string actionId)
    {
        attackPower = attackPower * (100 + TalentValue(encounter.Character, TalentModifierType.SkillDamagePercent, actionId)) / 100;
        if (HasEffect(encounter, CombatEffectTarget.Monster, CombatEffectType.Bleed))
            attackPower = attackPower * (100 + TalentValue(encounter.Character, TalentModifierType.DamageAgainstBleed)) / 100;
        if (HasEffect(encounter, CombatEffectTarget.Monster, CombatEffectType.Burn))
            attackPower = attackPower * (100 + TalentValue(encounter.Character, TalentModifierType.DamageAgainstBurn)) / 100;
        if (encounter.Character.CurrentHealth * 2 < stats.MaxHealth)
            attackPower = attackPower * (100 + TalentValue(encounter.Character, TalentModifierType.LowHealthDamage)) / 100;
        if (encounter.MonsterHealth * 100 <= encounter.MonsterTemplate.MaxHealth * 35)
            attackPower = attackPower * (100 + TalentValue(encounter.Character, TalentModifierType.ExecuteDamage)) / 100;
        return Math.Max(1, attackPower);
    }

    private static void TickMonsterDamageEffects(Encounter encounter)
    {
        foreach (var effect in encounter.Effects.Where(x => x.Target == CombatEffectTarget.Monster &&
                     x.Type is CombatEffectType.Bleed or CombatEffectType.Burn && x.RemainingTurns > 0))
        {
            encounter.MonsterHealth = Math.Max(0, encounter.MonsterHealth - effect.Potency * effect.Stacks);
            effect.RemainingTurns--;
        }
    }

    private static int TickRegeneration(Encounter encounter, int maxHealth)
    {
        if (TalentValue(encounter.Character, TalentModifierType.DisableRegeneration) > 0 &&
            encounter.Character.CurrentHealth * 100 <= maxHealth * 35) return 0;
        var healingPower = 100 + TalentValue(encounter.Character, TalentModifierType.HealingPower);
        var healed = 0;
        foreach (var effect in encounter.Effects.Where(x => x.Target == CombatEffectTarget.Character &&
                     x.Type == CombatEffectType.Regeneration && x.RemainingTurns > 0))
        {
            var before = encounter.Character.CurrentHealth;
            encounter.Character.CurrentHealth = Math.Min(maxHealth,
                encounter.Character.CurrentHealth + maxHealth * effect.Potency * healingPower / 10_000);
            healed += encounter.Character.CurrentHealth - before;
            effect.RemainingTurns--;
        }
        return healed;
    }

    private void AddOrRefreshEffect(Encounter encounter, CombatEffectTarget target, CombatEffectType type,
        int maxStacks, int potency, int duration, string source)
    {
        var effect = encounter.Effects.FirstOrDefault(x => x.Target == target && x.Type == type && x.RemainingTurns > 0);
        if (effect is null)
        {
            var created = new EncounterEffect
            {
                Id = Guid.NewGuid(), EncounterId = encounter.Id, Target = target, Type = type,
                Stacks = 1, Potency = potency, RemainingTurns = duration, SourceTalentId = source
            };
            encounter.Effects.Add(created);
            db.EncounterEffects.Add(created);
            return;
        }
        effect.Stacks = Math.Min(maxStacks, effect.Stacks + 1);
        effect.Potency = Math.Max(effect.Potency, potency);
        effect.RemainingTurns = Math.Max(effect.RemainingTurns, duration);
    }

    private static bool HasEffect(Encounter encounter, CombatEffectTarget target, CombatEffectType type) =>
        encounter.Effects.Any(x => x.Target == target && x.Type == type && x.RemainingTurns > 0);

    private static int TalentValue(Character character, TalentModifierType type, string? actionId = null) =>
        TalentCatalog.All.Where(x => x.Class == character.Class && x.Modifier.Type == type &&
                (x.Modifier.SkillId is null || string.Equals(x.Modifier.SkillId, actionId, StringComparison.OrdinalIgnoreCase)))
            .Join(character.Talents, x => x.Id, x => x.TalentId,
                (definition, talent) => definition.Modifier.Value * talent.Rank)
            .Sum();

    private static bool HasTalent(Character character, string talentId) =>
        character.Talents.Any(x => x.TalentId == talentId && x.Rank > 0);

    private async Task<Character> GetReadyCharacterAsync(Guid userId, CancellationToken ct)
    {
        var character = await CharacterQuery(userId).SingleOrDefaultAsync(ct)
            ?? throw new GameRuleException("Персонаж не найден.");
        if (!character.IsClassSelected) throw new GameRuleException("Сначала выберите класс персонажа.");
        if (character.CurrentHealth <= 0) throw new GameRuleException("Восстановитесь перед следующим сражением.");
        return character;
    }

    private static void EnsureCharacterIsInCity(Character character)
    {
        if (character.LocationId != GameDataIds.Everfall)
            throw new GameRuleException("Торговец находится в Эверфолле. Сначала вернитесь в город.");
    }

    private async Task<EncounterDto> AddEncounterAsync(Character character, MonsterTemplate monster, DungeonRun? run, CancellationToken ct)
    {
        var encounter = new Encounter
        {
            Id = Guid.NewGuid(), CharacterId = character.Id, MonsterTemplateId = monster.Id,
            MonsterTemplate = monster, MonsterHealth = monster.MaxHealth, CreatedAt = DateTime.UtcNow,
            DungeonRunId = run?.Id, DungeonRun = run
        };
        db.Encounters.Add(encounter);
        await db.SaveChangesAsync(ct);
        return await MapEncounterAsync(encounter, null, ct);
    }

    private Task<Encounter?> ActiveEncounterAsync(Guid characterId, CancellationToken ct) => db.Encounters
        .Include(x => x.MonsterTemplate).Include(x => x.Character).ThenInclude(x => x.Stats)
        .Include(x => x.Character).ThenInclude(x => x.Items).ThenInclude(x => x.ItemTemplate)
        .Include(x => x.Character).ThenInclude(x => x.Talents)
        .Include(x => x.SkillCooldowns)
        .Include(x => x.Effects)
        .SingleOrDefaultAsync(x => x.CharacterId == characterId && x.Status == EncounterStatus.Active, ct);

    private async Task EnsureNoActiveEncounterAsync(Guid userId, CancellationToken ct)
    {
        if (await db.Encounters.AnyAsync(x => x.Character.UserId == userId && x.Status == EncounterStatus.Active, ct))
            throw new GameConflictException("Сначала завершите текущее сражение.");
    }

    private Task<bool> HasDefeatedBossAsync(Guid characterId, string bossId, CancellationToken ct) =>
        db.Encounters.AnyAsync(x => x.CharacterId == characterId && x.MonsterTemplateId == bossId && x.Status == EncounterStatus.Won, ct);

    private IQueryable<Character> CharacterQuery(Guid userId) => db.Characters.Include(x => x.Stats)
        .Include(x => x.Items).ThenInclude(x => x.ItemTemplate).Include(x => x.LocationProgress)
        .Include(x => x.Talents).Where(x => x.UserId == userId);

    private static CharacterDto MapCharacter(Character character)
    {
        var stats = CalculateStats(character);
        return new CharacterDto(character.Id, character.Name, character.Class, character.Level, character.Experience,
            GameRules.ExperienceRequiredForNextLevel(character.Level), character.Gold,
            Math.Min(character.CurrentHealth, stats.MaxHealth), Math.Min(character.CurrentMana, stats.MaxMana),
            character.LocationId, character.IsClassSelected, stats);
    }

    private static CharacterStatsDto CalculateStats(Character character)
    {
        var gear = character.Items.Where(x => x.IsEquipped).ToList();
        var bonuses = TalentCatalog.All.Where(x => x.Class == character.Class && x.StatEffect is not null)
            .Join(character.Talents, x => x.Id, x => x.TalentId, (definition, talent) =>
                (Effect: definition.StatEffect!.Value, Value: definition.StatValuePerRank * talent.Rank))
            .GroupBy(x => x.Effect).ToDictionary(x => x.Key, x => x.Sum(v => v.Value));
        int Bonus(TalentEffectType effect) => bonuses.GetValueOrDefault(effect);
        var strength = character.Stats.Strength + Bonus(TalentEffectType.Strength);
        var dexterity = character.Stats.Dexterity + Bonus(TalentEffectType.Dexterity);
        var intelligence = character.Stats.Intelligence + Bonus(TalentEffectType.Intelligence);
        var vitality = character.Stats.Vitality + Bonus(TalentEffectType.Vitality);
        var primary = character.Class switch
        {
            CharacterClass.Warrior => strength,
            CharacterClass.Mage => intelligence,
            CharacterClass.Archer => dexterity,
            _ => throw new InvalidOperationException("Неизвестный класс персонажа.")
        };
        var baseHealth = 20 + vitality * 5 + (character.Level - 1) * 4;
        var maxMana = character.Class == CharacterClass.Mage ? 30 + intelligence * 5 : 0;
        var dodge = Math.Min(3_500, dexterity * 40 + Bonus(TalentEffectType.DodgeChance));
        dodge = Math.Min(3_500, dodge + TalentValue(character, TalentModifierType.DodgeChance));
        return new CharacterStatsDto(strength, dexterity, intelligence, vitality,
            primary + gear.Sum(x => x.AttackPower) + Bonus(TalentEffectType.AttackPower),
            gear.Sum(x => x.Armor) + Bonus(TalentEffectType.Armor),
            baseHealth + gear.Sum(x => x.Health) + Bonus(TalentEffectType.MaxHealth),
            maxMana + Bonus(TalentEffectType.MaxMana), dodge);
    }

    private static TalentTreeDto MapTalents(Character character)
    {
        var spent = character.Talents.Sum(x => x.Rank);
        var total = Math.Max(0, character.Level - 1);
        var nodes = TalentCatalog.All.Where(x => x.Class == character.Class).Select(definition =>
        {
            var rank = character.Talents.SingleOrDefault(x => x.TalentId == definition.Id)?.Rank ?? 0;
            var reason = GetTalentLockReason(character, definition, rank);
            return new TalentNodeDto(definition.Id, definition.Name, definition.Description, definition.Icon,
                definition.TreeType, definition.Specialization, definition.Kind, definition.Tier, definition.Column,
                rank, definition.MaxRank, definition.RequiredPointsInTree, definition.RequiredTalentIds,
                definition.RequiredAnyTalentIds, definition.ChoiceGroup, reason is null, reason);
        }).ToList();
        var basePoints = PointsInTree(character, TalentTreeType.Base);
        var specializationPoints = PointsInTree(character, TalentTreeType.Specialization);
        var canChoose = character.Specialization is null && character.Level >= TalentCatalog.SpecializationUnlockLevel &&
            basePoints >= TalentCatalog.RequiredBasePointsForSpecialization;
        var options = TalentCatalog.Specializations.Where(x => x.Class == character.Class).Select(x =>
        {
            var reason = character.Specialization is not null ? "Специализация уже выбрана."
                : character.Level < TalentCatalog.SpecializationUnlockLevel ? $"Требуется {TalentCatalog.SpecializationUnlockLevel} уровень."
                : basePoints < TalentCatalog.RequiredBasePointsForSpecialization ? $"Нужно {TalentCatalog.RequiredBasePointsForSpecialization} очков в базовом дереве."
                : null;
            return new SpecializationOptionDto(x.Id, x.Name, x.Description, x.Icon, reason is null, reason);
        }).ToList();
        return new TalentTreeDto(total, spent, basePoints, specializationPoints, Math.Max(0, total - spent),
            character.Specialization, canChoose, TalentCatalog.SpecializationUnlockLevel, options,
            MapResetQuote(character), nodes);
    }

    private static string? GetTalentLockReason(Character character, TalentDefinition definition, int rank)
    {
        if (rank >= definition.MaxRank) return "Достигнут максимальный ранг.";
        var spent = character.Talents.Sum(x => x.Rank);
        if (spent >= Math.Max(0, character.Level - 1)) return "Нет свободных очков талантов.";
        if (definition.TreeType == TalentTreeType.Specialization)
        {
            if (character.Specialization is null) return $"Сначала выберите специализацию на {TalentCatalog.SpecializationUnlockLevel} уровне.";
            if (character.Specialization != definition.Specialization) return "Талант принадлежит другой специализации.";
        }
        var treePoints = PointsInTree(character, definition.TreeType);
        if (treePoints < definition.RequiredPointsInTree)
            return $"Вложите ещё {definition.RequiredPointsInTree - treePoints} очк. в это дерево.";
        foreach (var id in definition.RequiredTalentIds)
        {
            var required = TalentCatalog.Get(id);
            var requiredRank = character.Talents.SingleOrDefault(x => x.TalentId == id)?.Rank ?? 0;
            if (requiredRank < required.MaxRank) return $"Сначала полностью изучите «{required.Name}».";
        }
        if (definition.RequiredAnyTalentIds.Count > 0 && !definition.RequiredAnyTalentIds.Any(id =>
                (character.Talents.SingleOrDefault(x => x.TalentId == id)?.Rank ?? 0) > 0))
            return "Сначала изучите один из связанных талантов предыдущей ступени.";
        if (definition.ChoiceGroup is not null)
        {
            var chosenIds = TalentCatalog.All.Where(x => x.ChoiceGroup == definition.ChoiceGroup && x.Id != definition.Id)
                .Select(x => x.Id).ToHashSet();
            if (character.Talents.Any(x => chosenIds.Contains(x.TalentId) && x.Rank > 0))
                return "Уже выбран взаимоисключающий талант.";
        }
        return null;
    }

    private static int PointsInTree(Character character, TalentTreeType treeType)
    {
        var ids = TalentCatalog.All.Where(x => x.Class == character.Class && x.TreeType == treeType)
            .Select(x => x.Id).ToHashSet();
        return character.Talents.Where(x => ids.Contains(x.TalentId)).Sum(x => x.Rank);
    }

    private static TalentResetQuoteDto MapResetQuote(Character character)
    {
        var isFree = !character.HasUsedFreeTalentReset;
        var cost = isFree ? 0 : 250 + character.Level * 50;
        return new TalentResetQuoteDto(isFree, cost, character.Gold >= cost);
    }

    private static ItemDto MapItem(ItemInstance item, Character? character = null)
    {
        var equipped = character?.Items.FirstOrDefault(x => x.IsEquipped && x.ItemTemplate.Slot == item.ItemTemplate.Slot && x.Id != item.Id);
        return new ItemDto(item.Id, item.ItemTemplate.Name, item.ItemTemplate.Description, item.Rarity,
            item.ItemTemplate.Slot, item.AttackPower, item.Armor, item.Health, item.IsEquipped,
            GameRules.CalculateSellPrice(item.Rarity, item.AttackPower, item.Armor, item.Health),
            item.IsEquipped ? 0 : item.AttackPower - (equipped?.AttackPower ?? 0),
            item.IsEquipped ? 0 : item.Armor - (equipped?.Armor ?? 0),
            item.IsEquipped ? 0 : item.Health - (equipped?.Health ?? 0));
    }

    private static IReadOnlyList<CombatEventDto> BuildCombatEvents(
        string actionName, bool protectedAction, bool missed,
        (int DamageDealt, int DamageReceived, int HealingReceived, bool Dodged, CombatRewardDto? Reward) result,
        int previousLevel, Encounter encounter)
    {
        var events = new List<CombatEventDto> { new(CombatEventType.Action, $"Использовано: {actionName}.") };
        if (missed) events.Add(new(CombatEventType.Miss, "Атака прошла мимо цели."));
        else events.Add(new(CombatEventType.Damage, $"Нанесено {result.DamageDealt} урона.", result.DamageDealt));
        if (protectedAction) events.Add(new(CombatEventType.Effect, "Защитный эффект уменьшает ответный урон."));
        if (result.HealingReceived > 0) events.Add(new(CombatEventType.Healing, $"Восстановлено {result.HealingReceived} здоровья.", result.HealingReceived));
        if (result.DamageReceived > 0) events.Add(new(CombatEventType.IncomingDamage, $"Получено {result.DamageReceived} урона.", result.DamageReceived));
        if (result.Dodged) events.Add(new(CombatEventType.Effect, "Ответный удар противника не достиг цели: уклонение."));
        foreach (var effect in encounter.Effects.Where(x => x.RemainingTurns > 0))
        {
            var name = effect.Type switch { CombatEffectType.Bleed => "Кровотечение", CombatEffectType.Burn => "Горение",
                CombatEffectType.Stun => "Оглушение", CombatEffectType.Regeneration => "Регенерация",
                CombatEffectType.DamageBoost => "Усиление", _ => "Эффект" };
            events.Add(new(CombatEventType.Effect, $"{name}: {effect.Stacks} стак., {effect.RemainingTurns} ход."));
        }
        if (encounter.Status == EncounterStatus.Won)
        {
            events.Add(new(CombatEventType.Victory, $"{encounter.MonsterTemplate.Name} повержен."));
            if (encounter.Character.Level > previousLevel)
                events.Add(new(CombatEventType.LevelUp, $"Новый уровень: {encounter.Character.Level}!", encounter.Character.Level));
            if (result.Reward is not null)
            {
                events.Add(new(CombatEventType.Reward,
                    $"Награда: {result.Reward.Experience} опыта и {result.Reward.Gold} золота."));
                if (result.Reward.Item is not null)
                    events.Add(new(CombatEventType.Loot, $"Найден предмет: {result.Reward.Item.Name}."));
            }
        }
        else if (encounter.Status == EncounterStatus.Lost)
            events.Add(new(CombatEventType.Defeat, "Герой пал в бою."));
        return events;
    }

    private async Task<EncounterDto> MapEncounterAsync(
        Encounter encounter, CombatRewardDto? reward, CancellationToken ct)
    {
        var stats = CalculateStats(encounter.Character);
        var templates = await db.SkillTemplates.Where(x => x.Class == encounter.Character.Class)
            .OrderBy(x => x.SortOrder).ToListAsync(ct);
        var skills = templates.Select(skill =>
        {
            var availableAt = encounter.SkillCooldowns
                .SingleOrDefault(x => x.SkillTemplateId == skill.Id)?.AvailableAtTurn ?? encounter.TurnNumber;
            return new SkillDto(skill.Id, skill.Class, skill.Name, skill.Description, skill.Icon,
                skill.UnlockLevel, encounter.Character.IsClassSelected && encounter.Character.Level >= skill.UnlockLevel,
                skill.CooldownTurns, Math.Max(0, availableAt - encounter.TurnNumber),
                skill.ManaCost + (HasTalent(encounter.Character, "arcanist-5") ? 4 : 0),
                encounter.Character.Level < skill.UnlockLevel ? $"Требуется {skill.UnlockLevel} уровень." : null);
        }).ToList();
        return new EncounterDto(encounter.Id, encounter.MonsterTemplate.Name, encounter.MonsterTemplate.Description,
            encounter.MonsterTemplate.Rank, encounter.MonsterHealth, encounter.MonsterTemplate.MaxHealth,
            encounter.Character.CurrentHealth, stats.MaxHealth, encounter.Character.CurrentMana, stats.MaxMana,
            encounter.Status, encounter.DungeonRunId,
            encounter.TurnNumber, skills, encounter.Effects.Where(x => x.RemainingTurns > 0)
                .Select(x => new CombatStatusDto(x.Target, x.Type, x.Stacks, x.RemainingTurns)).ToList(), reward);
    }
}
