using Elyndor.Domain;

namespace Elyndor.Domain.Tests;

internal static class TestGame
{
    public static Character CreateCharacter() => new()
    {
        Id = Guid.NewGuid(), Name = "Tester", Class = CharacterClass.Warrior,
        IsClassSelected = true, LocationId = GameDataIds.Everfall, CurrentHealth = 50,
        Stats = new CharacterStats { Strength = 8, Dexterity = 4, Intelligence = 2, Vitality = 6 }
    };

    public static ItemInstance CreateItem(Guid characterId, string templateId, int attack) => new()
    {
        Id = Guid.NewGuid(), CharacterId = characterId, ItemTemplateId = templateId,
        Rarity = ItemRarity.Common, AttackPower = attack, CreatedAt = DateTime.UtcNow
    };
}
