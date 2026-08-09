namespace Elyndor.Domain;

public sealed record TalentDefinition(
    string Id, CharacterClass Class, string Branch, string BranchDescription,
    string Name, string Description, string Icon, int Tier, int Column, int MaxRank,
    string? RequiredTalentId, TalentEffectType Effect, int ValuePerRank);

public static class TalentCatalog
{
    public static readonly IReadOnlyList<TalentDefinition> All =
    [
        T("war-power", CharacterClass.Warrior, "Натиск", "Сила и прямой урон.", "Мощь авангарда", "Сила +1 за ранг.", "⚔", 0, 0, 3, null, TalentEffectType.Strength, 1),
        T("war-heavy", CharacterClass.Warrior, "Натиск", "Сила и прямой урон.", "Тяжёлый замах", "Урон +2 за ранг.", "✦", 1, 0, 3, "war-power", TalentEffectType.AttackPower, 2),
        T("war-onslaught", CharacterClass.Warrior, "Натиск", "Сила и прямой урон.", "Несокрушимый натиск", "Урон +4.", "◆", 2, 0, 1, "war-heavy", TalentEffectType.AttackPower, 4),
        T("war-vitality", CharacterClass.Warrior, "Бастион", "Броня и запас здоровья.", "Закалённое тело", "Живучесть +1 за ранг.", "♥", 0, 1, 3, null, TalentEffectType.Vitality, 1),
        T("war-armor", CharacterClass.Warrior, "Бастион", "Броня и запас здоровья.", "Стальная кожа", "Броня +2 за ранг.", "◈", 1, 1, 3, "war-vitality", TalentEffectType.Armor, 2),
        T("war-fortress", CharacterClass.Warrior, "Бастион", "Броня и запас здоровья.", "Живая крепость", "Здоровье +12.", "♜", 2, 1, 1, "war-armor", TalentEffectType.MaxHealth, 12),
        T("war-dexterity", CharacterClass.Warrior, "Тактика", "Манёвренность и контроль защиты.", "Военная выучка", "Ловкость +1 за ранг.", "◎", 0, 2, 3, null, TalentEffectType.Dexterity, 1),
        T("war-footwork", CharacterClass.Warrior, "Тактика", "Манёвренность и контроль защиты.", "Работа ног", "Уклонение +1.5% за ранг.", "➹", 1, 2, 3, "war-dexterity", TalentEffectType.DodgeChance, 150),
        T("war-counter", CharacterClass.Warrior, "Тактика", "Манёвренность и контроль защиты.", "Боевой расчёт", "Броня +4.", "⌁", 2, 2, 1, "war-footwork", TalentEffectType.Armor, 4),

        T("mage-intellect", CharacterClass.Mage, "Аркана", "Интеллект и запас маны.", "Ясный разум", "Интеллект +1 за ранг.", "✧", 0, 0, 3, null, TalentEffectType.Intelligence, 1),
        T("mage-mana", CharacterClass.Mage, "Аркана", "Интеллект и запас маны.", "Глубокий источник", "Мана +8 за ранг.", "◉", 1, 0, 3, "mage-intellect", TalentEffectType.MaxMana, 8),
        T("mage-ascension", CharacterClass.Mage, "Аркана", "Интеллект и запас маны.", "Возвышение", "Интеллект +2.", "☄", 2, 0, 1, "mage-mana", TalentEffectType.Intelligence, 2),
        T("mage-force", CharacterClass.Mage, "Стихии", "Чистый магический урон.", "Сила стихий", "Урон +2 за ранг.", "✹", 0, 1, 3, null, TalentEffectType.AttackPower, 2),
        T("mage-focus", CharacterClass.Mage, "Стихии", "Чистый магический урон.", "Стихийный фокус", "Интеллект +1 за ранг.", "ϟ", 1, 1, 3, "mage-force", TalentEffectType.Intelligence, 1),
        T("mage-overflow", CharacterClass.Mage, "Стихии", "Чистый магический урон.", "Переполнение", "Урон +5.", "☼", 2, 1, 1, "mage-focus", TalentEffectType.AttackPower, 5),
        T("mage-vitality", CharacterClass.Mage, "Покров", "Выживаемость хрупкого заклинателя.", "Живая нить", "Живучесть +1 за ранг.", "♥", 0, 2, 3, null, TalentEffectType.Vitality, 1),
        T("mage-ward", CharacterClass.Mage, "Покров", "Выживаемость хрупкого заклинателя.", "Рунный покров", "Броня +2 за ранг.", "❄", 1, 2, 3, "mage-vitality", TalentEffectType.Armor, 2),
        T("mage-phase", CharacterClass.Mage, "Покров", "Выживаемость хрупкого заклинателя.", "Сдвиг фазы", "Уклонение +4%.", "☽", 2, 2, 1, "mage-ward", TalentEffectType.DodgeChance, 400),

        T("archer-dexterity", CharacterClass.Archer, "Меткость", "Ловкость и урон стрел.", "Верная рука", "Ловкость +1 за ранг.", "➶", 0, 0, 3, null, TalentEffectType.Dexterity, 1),
        T("archer-damage", CharacterClass.Archer, "Меткость", "Ловкость и урон стрел.", "Тугая тетива", "Урон +2 за ранг.", "⇶", 1, 0, 3, "archer-dexterity", TalentEffectType.AttackPower, 2),
        T("archer-master", CharacterClass.Archer, "Меткость", "Ловкость и урон стрел.", "Выстрел мастера", "Урон +4.", "◎", 2, 0, 1, "archer-damage", TalentEffectType.AttackPower, 4),
        T("archer-vitality", CharacterClass.Archer, "Выживание", "Здоровье и лёгкая броня.", "Лесная закалка", "Живучесть +1 за ранг.", "♣", 0, 1, 3, null, TalentEffectType.Vitality, 1),
        T("archer-health", CharacterClass.Archer, "Выживание", "Здоровье и лёгкая броня.", "Запас сил", "Здоровье +8 за ранг.", "♥", 1, 1, 3, "archer-vitality", TalentEffectType.MaxHealth, 8),
        T("archer-armor", CharacterClass.Archer, "Выживание", "Здоровье и лёгкая броня.", "Кожаный панцирь", "Броня +4.", "◈", 2, 1, 1, "archer-health", TalentEffectType.Armor, 4),
        T("archer-dodge", CharacterClass.Archer, "Ветер", "Уклонение и подвижность.", "Шаг ветра", "Уклонение +1.5% за ранг.", "➹", 0, 2, 3, null, TalentEffectType.DodgeChance, 150),
        T("archer-agility", CharacterClass.Archer, "Ветер", "Уклонение и подвижность.", "Быстрые пальцы", "Ловкость +1 за ранг.", "↟", 1, 2, 3, "archer-dodge", TalentEffectType.Dexterity, 1),
        T("archer-vanish", CharacterClass.Archer, "Ветер", "Уклонение и подвижность.", "Растворение", "Уклонение +5%.", "⌁", 2, 2, 1, "archer-agility", TalentEffectType.DodgeChance, 500)
    ];

    public static TalentDefinition Get(string id) => All.SingleOrDefault(x => x.Id == id)
        ?? throw new ArgumentOutOfRangeException(nameof(id));

    private static TalentDefinition T(string id, CharacterClass c, string branch, string branchDescription,
        string name, string description, string icon, int tier, int column, int maxRank,
        string? required, TalentEffectType effect, int value) =>
        new(id, c, branch, branchDescription, name, description, icon, tier, column, maxRank, required, effect, value);
}
