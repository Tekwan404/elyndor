namespace Elyndor.Domain;

public static class GameRules
{
    public const int ArmorScale = 100;
    public const int MinimumDamage = 1;
    public const int UncommonChanceBasisPoints = 2_000;
    public const int RareChanceBasisPoints = 500;
    public const int EpicChanceBasisPoints = 100;
    public const int BasisPoints = 10_000;
    public const int BossUnlockVictories = 5;
    public const int RecoveryGoldPerFiveHealth = 1;

    public static int CalculateDamage(int attackPower, int armor)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(attackPower);
        ArgumentOutOfRangeException.ThrowIfNegative(armor);
        var reduced = attackPower * ArmorScale / (ArmorScale + armor);
        return Math.Max(MinimumDamage, reduced);
    }

    public static long ExperienceRequiredForNextLevel(int level) => 100L * level;

    public static int CalculateMaxHealth(CharacterStats stats, int level) => 20 + stats.Vitality * 5 + (level - 1) * 4;

    public static int CalculateRecoveryCost(int currentHealth, int maxHealth) =>
        currentHealth >= maxHealth ? 0 : Math.Max(1, (maxHealth - Math.Max(0, currentHealth) + 4) / 5 * RecoveryGoldPerFiveHealth);

    public static int CalculateSellPrice(ItemRarity rarity, int attack, int armor, int health) =>
        Math.Max(1, (attack * 2 + armor + health / 2) * (1 + (int)rarity));

    public static int CalculateShopPrice(int attack, int armor, int health) =>
        Math.Max(8, attack * 5 + armor * 3 + health);

    public static void ApplyExperience(Character character, int experience)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(experience);
        character.Experience += experience;
        while (character.Experience >= ExperienceRequiredForNextLevel(character.Level))
        {
            character.Experience -= ExperienceRequiredForNextLevel(character.Level);
            character.Level++;
        }
    }
}
