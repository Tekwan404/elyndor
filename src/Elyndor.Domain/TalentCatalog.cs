namespace Elyndor.Domain;

public enum TalentKind
{
    Secondary,
    Damage
}

public sealed record TalentDefinition(
    string Id, CharacterClass Class, string Branch, string BranchDescription,
    string Name, string Description, string Icon, int Tier, int Column, int MaxRank,
    string? RequiredTalentId, int RequiredSecondaryPoints, TalentKind Kind,
    TalentEffectType Effect, int ValuePerRank);

public static class TalentCatalog
{
    public static readonly IReadOnlyList<TalentDefinition> All =
    [
        // Воин: сначала тело, доспех и техника, затем прямой урон.
        T("war-vitality", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Закалённое тело", "Живучесть +1 за ранг.", "♥", 0, 0, 3, null, 0, TalentKind.Secondary, TalentEffectType.Vitality, 1),
        T("war-armor", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Стальная кожа", "Броня +2 за ранг.", "◈", 0, 1, 3, null, 0, TalentKind.Secondary, TalentEffectType.Armor, 2),
        T("war-dexterity", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Боевая выучка", "Ловкость +1 за ранг.", "◎", 0, 2, 3, null, 0, TalentKind.Secondary, TalentEffectType.Dexterity, 1),
        T("war-fortress", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Запас сил", "Здоровье +8 за ранг.", "♜", 1, 0, 3, "war-vitality", 0, TalentKind.Secondary, TalentEffectType.MaxHealth, 8),
        T("war-power", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Мощь авангарда", "Сила +1 за ранг.", "⚔", 1, 1, 3, "war-armor", 0, TalentKind.Secondary, TalentEffectType.Strength, 1),
        T("war-footwork", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Работа ног", "Уклонение +1.5% за ранг.", "➹", 1, 2, 3, "war-dexterity", 0, TalentKind.Secondary, TalentEffectType.DodgeChance, 150),
        T("war-onslaught", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Кровавый натиск", "Урон +2 за ранг.", "✦", 2, 0, 3, "war-fortress", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("war-heavy", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Тяжёлый замах", "Урон +2 за ранг.", "◆", 2, 1, 3, "war-power", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("war-counter", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Ответный удар", "Урон +2 за ранг.", "↻", 2, 2, 3, "war-footwork", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("war-relentless", CharacterClass.Warrior, "Путь воина", "Сначала укрепите героя, затем откройте боевые таланты.", "Неудержимость", "Урон +6.", "♛", 3, 1, 1, "war-heavy", 9, TalentKind.Damage, TalentEffectType.AttackPower, 6),

        // Маг: выживаемость и мана подготавливают доступ к разрушительным узлам.
        T("mage-vitality", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Живая нить", "Живучесть +1 за ранг.", "♥", 0, 0, 3, null, 0, TalentKind.Secondary, TalentEffectType.Vitality, 1),
        T("mage-ward", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Рунный покров", "Броня +2 за ранг.", "❄", 0, 1, 3, null, 0, TalentKind.Secondary, TalentEffectType.Armor, 2),
        T("mage-phase", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Сдвиг фазы", "Уклонение +1.5% за ранг.", "☽", 0, 2, 3, null, 0, TalentKind.Secondary, TalentEffectType.DodgeChance, 150),
        T("mage-mana", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Глубокий источник", "Мана +8 за ранг.", "◉", 1, 0, 3, "mage-vitality", 0, TalentKind.Secondary, TalentEffectType.MaxMana, 8),
        T("mage-intellect", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Ясный разум", "Интеллект +1 за ранг.", "✧", 1, 1, 3, "mage-ward", 0, TalentKind.Secondary, TalentEffectType.Intelligence, 1),
        T("mage-dexterity", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Быстрые руны", "Ловкость +1 за ранг.", "◇", 1, 2, 3, "mage-phase", 0, TalentKind.Secondary, TalentEffectType.Dexterity, 1),
        T("mage-ascension", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Поток бездны", "Урон +2 за ранг.", "☄", 2, 0, 3, "mage-mana", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("mage-force", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Сила стихий", "Урон +2 за ранг.", "✹", 2, 1, 3, "mage-intellect", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("mage-focus", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Боевой фокус", "Урон +2 за ранг.", "◌", 2, 2, 3, "mage-dexterity", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("mage-overflow", CharacterClass.Mage, "Путь мага", "Защитные руны и контроль маны питают разрушительную магию.", "Переполнение", "Урон +6.", "☼", 3, 1, 1, "mage-force", 9, TalentKind.Damage, TalentEffectType.AttackPower, 6),

        // Лучник: мобильность и выживание открывают пути нанесения урона.
        T("archer-vitality", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Лесная закалка", "Живучесть +1 за ранг.", "♣", 0, 0, 3, null, 0, TalentKind.Secondary, TalentEffectType.Vitality, 1),
        T("archer-armor", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Кожаный панцирь", "Броня +2 за ранг.", "◈", 0, 1, 3, null, 0, TalentKind.Secondary, TalentEffectType.Armor, 2),
        T("archer-dodge", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Шаг ветра", "Уклонение +1.5% за ранг.", "➹", 0, 2, 3, null, 0, TalentKind.Secondary, TalentEffectType.DodgeChance, 150),
        T("archer-health", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Запас сил", "Здоровье +8 за ранг.", "♥", 1, 0, 3, "archer-vitality", 0, TalentKind.Secondary, TalentEffectType.MaxHealth, 8),
        T("archer-dexterity", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Верная рука", "Ловкость +1 за ранг.", "➶", 1, 1, 3, "archer-armor", 0, TalentKind.Secondary, TalentEffectType.Dexterity, 1),
        T("archer-agility", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Быстрые пальцы", "Ловкость +1 за ранг.", "↟", 1, 2, 3, "archer-dodge", 0, TalentKind.Secondary, TalentEffectType.Dexterity, 1),
        T("archer-vanish", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Удар из тени", "Урон +2 за ранг.", "◐", 2, 0, 3, "archer-health", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("archer-damage", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Тугая тетива", "Урон +2 за ранг.", "⇶", 2, 1, 3, "archer-dexterity", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("archer-master", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Выстрел мастера", "Урон +2 за ранг.", "◎", 2, 2, 3, "archer-agility", 6, TalentKind.Damage, TalentEffectType.AttackPower, 2),
        T("archer-deadeye", CharacterClass.Archer, "Путь лучника", "Подготовка охотника открывает смертоносные приёмы.", "Смертельный глаз", "Урон +6.", "♠", 3, 1, 1, "archer-damage", 9, TalentKind.Damage, TalentEffectType.AttackPower, 6)
    ];

    public static TalentDefinition Get(string id) => All.SingleOrDefault(x => x.Id == id)
        ?? throw new ArgumentOutOfRangeException(nameof(id));

    private static TalentDefinition T(string id, CharacterClass characterClass, string branch, string branchDescription,
        string name, string description, string icon, int tier, int column, int maxRank,
        string? required, int requiredSecondaryPoints, TalentKind kind, TalentEffectType effect, int value) =>
        new(id, characterClass, branch, branchDescription, name, description, icon, tier, column, maxRank,
            required, requiredSecondaryPoints, kind, effect, value);
}
