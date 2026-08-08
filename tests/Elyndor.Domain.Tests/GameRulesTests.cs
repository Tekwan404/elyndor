using Elyndor.Domain;

namespace Elyndor.Domain.Tests;

public sealed class GameRulesTests
{
    [Theory]
    [InlineData(10, 0, 10)]
    [InlineData(10, 100, 5)]
    [InlineData(10, 300, 2)]
    [InlineData(0, 100, 1)]
    public void CalculateDamage_AppliesArmorReductionAndMinimum(int attack, int armor, int expected) =>
        Assert.Equal(expected, GameRules.CalculateDamage(attack, armor));

    [Fact]
    public void ApplyExperience_SupportsMultipleLevelUps()
    {
        var character = TestGame.CreateCharacter();
        GameRules.ApplyExperience(character, 350);
        Assert.Equal(3, character.Level);
        Assert.Equal(50, character.Experience);
    }
}
