using Elyndor.Application;
using Elyndor.Domain;
using Elyndor.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Elyndor.Domain.Tests;

public sealed class GameServiceTests : IAsyncLifetime
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private GameDbContext db = null!;
    private readonly Guid userId = Guid.NewGuid();
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await connection.OpenAsync();
        db = new GameDbContext(new DbContextOptionsBuilder<GameDbContext>().UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync();
        db.Users.Add(new GameUser { Id = userId, DisplayName = "Tester", Character = TestGame.CreateCharacter() });
        await db.SaveChangesAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await db.DisposeAsync();
        await connection.DisposeAsync();
    }

    [Fact]
    public async Task StartHunt_UsesWeightedLocationEncounterTable()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.LocationId = GameDataIds.EirwoodForest;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new QueueRandom(50));

        var encounter = await game.StartHuntAsync(userId, CancellationToken);

        Assert.NotEqual("Древний Мшистый Хребет", encounter.MonsterName);
        Assert.NotEqual(MonsterRank.Boss, encounter.MonsterRank);
    }

    [Fact]
    public async Task Victory_GrantsLootExperienceAndGoldOnlyOnce()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.LocationId = GameDataIds.EirwoodForest;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());
        var encounter = await game.StartHuntAsync(userId, CancellationToken);

        CombatActionResultDto result;
        do { result = await game.ActAsync(userId, encounter.Id, CombatAction.BasicAttack, CancellationToken); }
        while (result.Encounter.Status == EncounterStatus.Active);

        Assert.NotNull(result.Encounter.Reward?.Item);
        Assert.Equal(ItemRarity.Rare, result.Encounter.Reward!.Item!.Rarity);
        var rewarded = await game.GetCharacterAsync(userId, CancellationToken);
        await Assert.ThrowsAsync<GameConflictException>(() => game.ActAsync(userId, encounter.Id, CombatAction.BasicAttack, CancellationToken));
        var afterRetry = await game.GetCharacterAsync(userId, CancellationToken);
        Assert.Equal(rewarded.Experience, afterRetry.Experience);
        Assert.Equal(rewarded.Gold, afterRetry.Gold);
        Assert.Single(await game.GetInventoryAsync(userId, CancellationToken));
    }

    [Fact]
    public async Task Equip_ReplacesItemInSameSlotAndRecalculatesStats()
    {
        var character = await db.Characters.Include(x => x.Items).SingleAsync(CancellationToken);
        var first = TestGame.CreateItem(character.Id, "rusty-sword", 4);
        var second = TestGame.CreateItem(character.Id, "eirwood-blade", 8);
        db.ItemInstances.AddRange(first, second);
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());

        await game.EquipAsync(userId, first.Id, CancellationToken);
        var updated = await game.EquipAsync(userId, second.Id, CancellationToken);

        var inventory = await game.GetInventoryAsync(userId, CancellationToken);
        Assert.False(inventory.Single(x => x.Id == first.Id).IsEquipped);
        Assert.True(inventory.Single(x => x.Id == second.Id).IsEquipped);
        Assert.Equal(16, updated.Stats.AttackPower);
    }

    [Fact]
    public async Task Unequip_PersistsHealthClampedToNewMaximum()
    {
        var character = await db.Characters.Include(x => x.Items).SingleAsync(CancellationToken);
        var item = TestGame.CreateItem(character.Id, "basalt-helm", 0);
        item.Health = 20;
        item.IsEquipped = true;
        db.ItemInstances.Add(item);
        await db.SaveChangesAsync(CancellationToken);
        character.CurrentHealth = GameRules.CalculateMaxHealth(character.Stats, character.Level) + item.Health;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());

        var result = await game.UnequipAsync(userId, item.Id, CancellationToken);
        db.ChangeTracker.Clear();
        var persistedHealth = await db.Characters.Select(x => x.CurrentHealth).SingleAsync(CancellationToken);

        Assert.Equal(result.Stats.MaxHealth, result.CurrentHealth);
        Assert.Equal(result.Stats.MaxHealth, persistedHealth);
    }

    [Fact]
    public async Task Sell_IsAtomicAndSameRequestCannotRewardTwice()
    {
        var character = await db.Characters.Include(x => x.Items).SingleAsync(CancellationToken);
        var item = TestGame.CreateItem(character.Id, "rusty-sword", 4);
        item.Armor = 2;
        db.ItemInstances.Add(item);
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());
        var request = new SellItemsRequest(Guid.NewGuid(), [item.Id]);

        var first = await game.SellItemsAsync(userId, request, false, CancellationToken);
        var retry = await game.SellItemsAsync(userId, request, false, CancellationToken);

        Assert.True(first.GoldChanged > 0);
        Assert.Equal(first.Gold, retry.Gold);
        Assert.True(retry.WasAlreadyProcessed);
        Assert.Empty(await game.GetInventoryAsync(userId, CancellationToken));
    }

    [Fact]
    public async Task Sell_RejectsEquippedItem()
    {
        var character = await db.Characters.Include(x => x.Items).SingleAsync(CancellationToken);
        var item = TestGame.CreateItem(character.Id, "rusty-sword", 4);
        item.IsEquipped = true;
        db.ItemInstances.Add(item);
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());

        await Assert.ThrowsAsync<GameRuleException>(() => game.SellItemsAsync(userId,
            new SellItemsRequest(Guid.NewGuid(), [item.Id]), false, CancellationToken));

        Assert.Single(await game.GetInventoryAsync(userId, CancellationToken));
    }

    [Fact]
    public async Task ShopPurchase_IsAtomicAndIdempotent()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.Gold = 100;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());
        var request = new BuyShopItemRequest(Guid.NewGuid(), "rusty-sword");

        var first = await game.BuyShopItemAsync(userId, request, CancellationToken);
        var retry = await game.BuyShopItemAsync(userId, request, CancellationToken);

        Assert.Equal(first.Gold, retry.Gold);
        Assert.True(retry.WasAlreadyProcessed);
        Assert.Single(await game.GetInventoryAsync(userId, CancellationToken));
        Assert.Single(await db.EconomyOperations.Where(x => x.Type == "ShopPurchase").ToListAsync(CancellationToken));
    }

    [Fact]
    public async Task PowerStrike_CanMissAndMonsterStillRetaliates()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.LocationId = GameDataIds.EirwoodForest;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new QueueRandom(0, 9_000));
        var encounter = await game.StartHuntAsync(userId, CancellationToken);

        var result = await game.ActAsync(userId, encounter.Id, CombatAction.PowerStrike, CancellationToken);

        Assert.True(result.PowerStrikeMissed);
        Assert.Equal(0, result.DamageDealt);
        Assert.True(result.DamageReceived > 0);
        Assert.Equal(encounter.MonsterHealth, result.Encounter.MonsterHealth);
    }

    [Fact]
    public async Task BossVictory_UnlocksSecondLocationAndFullDungeonRun()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.LocationId = GameDataIds.EirwoodForest;
        db.CharacterLocationProgress.Add(new CharacterLocationProgress
        {
            CharacterId = character.Id,
            LocationId = GameDataIds.EirwoodForest,
            Victories = GameRules.BossUnlockVictories
        });
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());

        var boss = await game.StartBossAsync(userId, CancellationToken);
        var bossEntity = await db.Encounters.SingleAsync(x => x.Id == boss.Id, CancellationToken);
        bossEntity.MonsterHealth = 1;
        await db.SaveChangesAsync(CancellationToken);
        var bossResult = await game.ActAsync(userId, boss.Id, CombatAction.BasicAttack, CancellationToken);

        Assert.Equal(EncounterStatus.Won, bossResult.Encounter.Status);
        var world = await game.GetWorldAsync(userId, CancellationToken);
        Assert.True(world.Single(x => x.Id == GameDataIds.AshenHighlands).IsUnlocked);
        await game.TravelAsync(userId, GameDataIds.AshenHighlands, CancellationToken);

        var encounter = await game.StartDungeonAsync(userId, GameDataIds.SunkenRootvault, CancellationToken);
        for (var stage = 1; stage <= 4; stage++)
        {
            var entity = await db.Encounters.SingleAsync(x => x.Id == encounter.Id, CancellationToken);
            entity.MonsterHealth = 1;
            await db.SaveChangesAsync(CancellationToken);
            var result = await game.ActAsync(userId, encounter.Id, CombatAction.BasicAttack, CancellationToken);
            Assert.Equal(EncounterStatus.Won, result.Encounter.Status);
            if (stage < 4)
                encounter = await game.ContinueDungeonAsync(userId, result.Encounter.DungeonRunId!.Value, CancellationToken);
        }

        var run = await db.DungeonRuns.SingleAsync(CancellationToken);
        Assert.Equal(DungeonRunStatus.Completed, run.Status);
        Assert.Equal(4, run.CurrentStageIndex);
    }

    [Fact]
    public async Task SelectClass_IsOneTimeAndAppliesAuthoritativeStartingStats()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.IsClassSelected = false;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());

        var selected = await game.SelectClassAsync(userId, CharacterClass.Mage, CancellationToken);

        Assert.True(selected.IsClassSelected);
        Assert.Equal(CharacterClass.Mage, selected.Class);
        Assert.Equal(9, selected.Stats.Intelligence);
        Assert.Equal(45, selected.Stats.MaxHealth);
        await Assert.ThrowsAsync<GameConflictException>(() =>
            game.SelectClassAsync(userId, CharacterClass.Archer, CancellationToken));
    }

    [Fact]
    public async Task Skill_RequiresLevelAndEnforcesTurnCooldown()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.LocationId = GameDataIds.EirwoodForest;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());
        var encounter = await game.StartHuntAsync(userId, CancellationToken);

        await Assert.ThrowsAsync<GameRuleException>(() =>
            game.UseSkillAsync(userId, encounter.Id, "warrior-armor-break", CancellationToken));

        var result = await game.UseSkillAsync(userId, encounter.Id, "warrior-shield-wall", CancellationToken);

        Assert.True(result.DamageDealt > 0);
        Assert.Equal(2, result.Encounter.TurnNumber);
        Assert.Equal(1, result.Encounter.Skills.Single(x => x.Id == "warrior-shield-wall").RemainingCooldown);
        await Assert.ThrowsAsync<GameConflictException>(() =>
            game.UseSkillAsync(userId, encounter.Id, "warrior-shield-wall", CancellationToken));
    }

    [Fact]
    public async Task Talents_UseLevelPointsAndApplyAuthoritativeStats()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.Level = 8;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());

        await Assert.ThrowsAsync<GameRuleException>(() =>
            game.LearnTalentAsync(userId, "war-heavy", CancellationToken));
        for (var rank = 0; rank < 3; rank++) await game.LearnTalentAsync(userId, "war-armor", CancellationToken);
        for (var rank = 0; rank < 3; rank++) await game.LearnTalentAsync(userId, "war-power", CancellationToken);
        await game.LearnTalentAsync(userId, "war-heavy", CancellationToken);

        var updated = await game.GetCharacterAsync(userId, CancellationToken);
        var tree = await game.GetTalentsAsync(userId, CancellationToken);
        Assert.Equal(11, updated.Stats.Strength);
        Assert.Equal(13, updated.Stats.AttackPower);
        Assert.Equal(0, tree.AvailablePoints);
        Assert.Equal(6, tree.SecondaryPoints);
    }

    [Fact]
    public async Task DamageTalent_RequiresSecondaryInvestmentBeyondItsPrerequisite()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.Level = 8;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());

        for (var rank = 0; rank < 3; rank++)
            await game.LearnTalentAsync(userId, "war-vitality", CancellationToken);

        var error = await Assert.ThrowsAsync<GameRuleException>(() =>
            game.LearnTalentAsync(userId, "war-onslaught", CancellationToken));

        Assert.Contains("второстепенные таланты", error.Message);
    }

    [Fact]
    public async Task MageSkill_SpendsManaAndBasicAttackRestoresIt()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        ClassCatalog.Apply(character, CharacterClass.Mage);
        character.LocationId = GameDataIds.EirwoodForest;
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());
        var encounter = await game.StartHuntAsync(userId, CancellationToken);

        var spell = await game.UseSkillAsync(userId, encounter.Id, "mage-firebolt", CancellationToken);
        var attack = await game.ActAsync(userId, encounter.Id, CombatAction.BasicAttack, CancellationToken);

        Assert.Equal(encounter.CharacterMana - 8, spell.Encounter.CharacterMana);
        Assert.Equal(spell.Encounter.CharacterMana + 3, attack.Encounter.CharacterMana);
    }

    [Fact]
    public async Task DevelopmentAdmin_ResetRemovesPlayerProgressAndActiveCombat()
    {
        var character = await db.Characters.SingleAsync(CancellationToken);
        character.LocationId = GameDataIds.EirwoodForest;
        character.Level = 8;
        character.Gold = 5_000;
        db.CharacterLocationProgress.Add(new CharacterLocationProgress
        {
            CharacterId = character.Id, LocationId = GameDataIds.EirwoodForest, Victories = 4
        });
        await db.SaveChangesAsync(CancellationToken);
        var game = new GameService(db, new MinimumRandom());
        await game.StartHuntAsync(userId, CancellationToken);
        var admin = new DevelopmentAdminService(db);

        var state = await admin.ResetAsync(userId, CancellationToken);

        Assert.Equal(1, state.Level);
        Assert.Equal(0, state.Gold);
        Assert.Equal(GameDataIds.Everfall, state.LocationId);
        Assert.Equal(0, state.ActiveEncounters);
        Assert.Empty(await db.CharacterLocationProgress.ToListAsync(CancellationToken));
    }
}

internal sealed class MinimumRandom : IRandomSource
{
    public int Next(int minInclusive, int maxExclusive) => minInclusive;
}

internal sealed class QueueRandom(params int[] values) : IRandomSource
{
    private readonly Queue<int> values = new(values);
    public int Next(int minInclusive, int maxExclusive) => values.Count == 0 ? minInclusive : values.Dequeue();
}
