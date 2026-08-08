using Elyndor.Domain;
using Elyndor.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Elyndor.Api;

internal static class DevelopmentData
{
    public static async Task EnsureAsync(GameDbContext db)
    {
        var existing = await db.Users.Include(x => x.Character)
            .SingleOrDefaultAsync(x => x.Id == DevelopmentIdentity.UserId);
        if (existing is not null)
        {
            if (existing.DisplayName == "Arin") existing.DisplayName = "Арин";
            if (existing.Character?.Name == "Arin") existing.Character.Name = "Арин";
            await db.SaveChangesAsync();
            return;
        }
        db.Users.Add(new GameUser
        {
            Id = DevelopmentIdentity.UserId,
            DisplayName = "Арин",
            Character = new Character
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                Name = "Арин", Class = CharacterClass.Warrior, LocationId = GameDataIds.Everfall,
                CurrentHealth = 50,
                Stats = new CharacterStats { Strength = 8, Dexterity = 4, Intelligence = 2, Vitality = 6 }
            }
        });
        await db.SaveChangesAsync();
    }
}
