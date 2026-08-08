using Elyndor.Domain;
using Elyndor.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Elyndor.Domain.Tests;

public sealed class GameContentTests : IAsyncLifetime
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private GameDbContext db = null!;
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await connection.OpenAsync(CancellationToken);
        db = new GameDbContext(new DbContextOptionsBuilder<GameDbContext>().UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync(CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await db.DisposeAsync();
        await connection.DisposeAsync();
    }

    [Fact]
    public async Task Seed_HasTwoFullCombatLocationsAndMoreThanThirtyRegularMonsters()
    {
        var combatLocations = await db.Locations.CountAsync(x => x.Type == LocationType.CombatZone, CancellationToken);
        var regularMonsters = await db.MonsterTemplates.CountAsync(
            x => x.Rank == MonsterRank.Common || x.Rank == MonsterRank.Elite, CancellationToken);
        var regionalBosses = await db.MonsterTemplates.CountAsync(x => x.Rank == MonsterRank.Boss, CancellationToken);

        Assert.Equal(2, combatLocations);
        Assert.True(regularMonsters > 30);
        Assert.Equal(2, regionalBosses);
    }

    [Fact]
    public async Task Seed_HasAtLeastTwoItemsForEveryEquipmentSlot()
    {
        var counts = await db.ItemTemplates.GroupBy(x => x.Slot)
            .Select(x => new { Slot = x.Key, Count = x.Count() }).ToListAsync(CancellationToken);

        foreach (var slot in Enum.GetValues<EquipmentSlot>())
            Assert.True(counts.Single(x => x.Slot == slot).Count >= 2, $"Slot {slot} needs at least two items.");
    }

    [Fact]
    public async Task Seed_HasPlayableDungeonWithMultipleStagesAndBoss()
    {
        var dungeon = await db.DungeonTemplates.Include(x => x.Stages).ThenInclude(x => x.MonsterTemplate)
            .SingleAsync(CancellationToken);

        Assert.True(dungeon.Stages.Count >= 3);
        Assert.Equal(MonsterRank.DungeonBoss, dungeon.Stages.OrderBy(x => x.StageIndex).Last().MonsterTemplate.Rank);
    }

    [Fact]
    public async Task Seed_AllPlayerFacingContentIsLocalizedIntoRussian()
    {
        var texts = (await db.Locations.Select(x => new[] { x.Name, x.Description }).ToListAsync(CancellationToken))
            .Concat(await db.MonsterTemplates.Select(x => new[] { x.Name, x.Description }).ToListAsync(CancellationToken))
            .Concat(await db.ItemTemplates.Select(x => new[] { x.Name, x.Description }).ToListAsync(CancellationToken))
            .Concat(await db.DungeonTemplates.Select(x => new[] { x.Name, x.Description }).ToListAsync(CancellationToken))
            .Concat((await db.DungeonStages.Select(x => x.Name).ToListAsync(CancellationToken)).Select(x => new[] { x }))
            .SelectMany(x => x);

        Assert.All(texts, text => Assert.Matches(new Regex("[А-Яа-яЁё]"), text));
    }

    [Fact]
    public async Task Seed_EachClassHasTwoStartingAndThreeProgressionSkills()
    {
        foreach (var characterClass in Enum.GetValues<CharacterClass>())
        {
            var skills = await db.SkillTemplates.Where(x => x.Class == characterClass)
                .OrderBy(x => x.UnlockLevel).ToListAsync(CancellationToken);

            Assert.Equal(5, skills.Count);
            Assert.Equal(2, skills.Count(x => x.UnlockLevel == 1));
            Assert.Equal([3, 5, 8], skills.Where(x => x.UnlockLevel > 1).Select(x => x.UnlockLevel));
        }
    }
}
