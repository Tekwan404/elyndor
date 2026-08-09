namespace Elyndor.Domain;

public sealed record ClassDefinition(
    CharacterClass Class, string Name, string Description,
    int Strength, int Dexterity, int Intelligence, int Vitality);

public static class ClassCatalog
{
    public static readonly IReadOnlyList<ClassDefinition> All =
    [
        new(CharacterClass.Warrior, "Воин", "Стойкий боец ближнего боя: высокая живучесть и сильные прямые удары.", 8, 4, 2, 7),
        new(CharacterClass.Mage, "Маг", "Повелитель стихий: пробивает броню магией, но требует осторожной игры.", 2, 4, 9, 5),
        new(CharacterClass.Archer, "Лучник", "Подвижный стрелок: точные атаки, уклонение и высокий взрывной урон.", 4, 9, 3, 6)
    ];

    public static ClassDefinition Get(CharacterClass characterClass) =>
        All.SingleOrDefault(x => x.Class == characterClass)
        ?? throw new ArgumentOutOfRangeException(nameof(characterClass));

    public static void Apply(Character character, CharacterClass characterClass)
    {
        var definition = Get(characterClass);
        character.Class = characterClass;
        character.Stats.Strength = definition.Strength;
        character.Stats.Dexterity = definition.Dexterity;
        character.Stats.Intelligence = definition.Intelligence;
        character.Stats.Vitality = definition.Vitality;
        character.CurrentHealth = GameRules.CalculateMaxHealth(character.Stats, character.Level);
        character.CurrentMana = characterClass == CharacterClass.Mage ? 30 + definition.Intelligence * 5 : 0;
    }
}
