namespace Elyndor.Domain;

public sealed record TalentModifier(TalentModifierType Type, int Value, string? SkillId = null);

public sealed record TalentDefinition(
    string Id, CharacterClass Class, CharacterSpecialization? Specialization, TalentTreeType TreeType,
    string Name, string Description, string Icon, int Tier, int Column, int MaxRank,
    int RequiredPointsInTree, IReadOnlyList<string> RequiredTalentIds, IReadOnlyList<string> RequiredAnyTalentIds,
    string? ChoiceGroup, TalentKind Kind, TalentEffectType? StatEffect, int StatValuePerRank,
    TalentModifier Modifier);

public sealed record SpecializationDefinition(
    CharacterSpecialization Id, CharacterClass Class, string Name, string Description, string Icon);

public static class TalentCatalog
{
    public const int SpecializationUnlockLevel = 15;
    public const int RequiredBasePointsForSpecialization = 8;

    public static readonly IReadOnlyList<SpecializationDefinition> Specializations =
    [
        new(CharacterSpecialization.Berserker, CharacterClass.Warrior, "Берсерк", "Риск, низкое здоровье и кровотечение.", "⚔"),
        new(CharacterSpecialization.Guardian, CharacterClass.Warrior, "Страж", "Блокирование, оглушение и восстановление.", "◈"),
        new(CharacterSpecialization.BloodKnight, CharacterClass.Warrior, "Кровавый рыцарь", "Кровотечение превращается в защиту и лечение.", "♥"),
        new(CharacterSpecialization.Pyromancer, CharacterClass.Mage, "Пиромант", "Накладывает и взрывает горение.", "✹"),
        new(CharacterSpecialization.Cryomancer, CharacterClass.Mage, "Криомант", "Контролирует противника оглушением.", "❄"),
        new(CharacterSpecialization.Arcanist, CharacterClass.Mage, "Арканист", "Управляет маной и перезарядками.", "✧"),
        new(CharacterSpecialization.Marksman, CharacterClass.Archer, "Меткий стрелок", "Точные выстрелы и добивание целей.", "◎"),
        new(CharacterSpecialization.Hunter, CharacterClass.Archer, "Охотник", "Кровотечение, контроль и выживание.", "♣"),
        new(CharacterSpecialization.ShadowRanger, CharacterClass.Archer, "Теневой следопыт", "Уклонение подготавливает смертельную атаку.", "◐")
    ];

    public static readonly IReadOnlyList<TalentDefinition> All = Build();

    public static TalentDefinition Get(string id) => All.SingleOrDefault(x => x.Id == id)
        ?? throw new ArgumentOutOfRangeException(nameof(id));

    public static SpecializationDefinition GetSpecialization(CharacterSpecialization id) =>
        Specializations.Single(x => x.Id == id);

    private static IReadOnlyList<TalentDefinition> Build()
    {
        var nodes = new List<TalentDefinition>();
        AddWarriorBase(nodes); AddMageBase(nodes); AddArcherBase(nodes);

        AddSpecialization(nodes, CharacterClass.Warrior, CharacterSpecialization.Berserker, "berserker", [
            ("Открытая рана", "Кровотечение от Рассекающего удара сильнее.", TalentModifierType.StatusPower, 20, "warrior-cleave"),
            ("Запах крови", "Атаки наносят больше урона истекающей кровью цели.", TalentModifierType.DamageAgainstBleed, 12, null),
            ("Топливо боли", "Урон возрастает, когда здоровье ниже половины.", TalentModifierType.LowHealthDamage, 12, null),
            ("Дикий разгон", "Натиск становится точнее против цели с кровотечением.", TalentModifierType.SkillDamagePercent, 25, "PowerStrike"),
            ("Безрассудная сила", "Натиск сильнее, но ответный удар опаснее.", TalentModifierType.SkillDamagePercent, 45, "PowerStrike"),
            ("Кровавый порыв", "Кровотечение запускает восстановление здоровья.", TalentModifierType.Regeneration, 3, null),
            ("Неудержимая ярость", "Ниже 35% здоровья урон резко растёт, но регенерация отключена.", TalentModifierType.DisableRegeneration, 35, null)
        ]);
        AddSpecialization(nodes, CharacterClass.Warrior, CharacterSpecialization.Guardian, "guardian", [
            ("Укреплённая стена", "Стена щитов сильнее снижает входящий урон.", TalentModifierType.IncomingDamageReduction, 12, "warrior-shield-wall"),
            ("Удар щитом", "Защита может оглушить противника.", TalentModifierType.StunChance, 1200, "Guard"),
            ("Несломленный", "Восстановление сильнее при низком здоровье.", TalentModifierType.HealingPower, 20, null),
            ("Железная крепость", "Стена щитов почти отменяет ответный урон.", TalentModifierType.IncomingDamageReduction, 20, "warrior-shield-wall"),
            ("Возмездие", "Защита усиливает следующую атаку.", TalentModifierType.OnDodgeDamage, 30, "Guard"),
            ("Стоять насмерть", "Оглушение запускает регенерацию.", TalentModifierType.Regeneration, 4, null),
            ("Живая крепость", "Один раз за бой смертельный удар оставляет 1 здоровья.", TalentModifierType.PreventLethalDamage, 1, null)
        ]);
        AddSpecialization(nodes, CharacterClass.Warrior, CharacterSpecialization.BloodKnight, "blood-knight", [
            ("Кровопускание", "Навыки накладывают более сильное кровотечение.", TalentModifierType.StatusPower, 18, null),
            ("Багровое насыщение", "Урон по кровоточащей цели лечит героя.", TalentModifierType.HealingPower, 12, null),
            ("Кровавая броня", "Кровотечение снижает получаемый урон.", TalentModifierType.IncomingDamageReduction, 8, null),
            ("Глубокие раны", "Максимум стаков кровотечения увеличен.", TalentModifierType.MaxStatusStacks, 1, null),
            ("Кровавый щит", "Регенерация дополнительно снижает входящий урон.", TalentModifierType.IncomingDamageReduction, 12, null),
            ("Ритуал крови", "Второе дыхание усиливает кровотечение.", TalentModifierType.ApplyBleed, 28, "warrior-second-wind"),
            ("Багровый договор", "Кровотечение лечит героя при каждом срабатывании.", TalentModifierType.Regeneration, 4, null)
        ]);

        AddSpecialization(nodes, CharacterClass.Mage, CharacterSpecialization.Pyromancer, "pyromancer", [
            ("Жаркое пламя", "Горение наносит больше урона.", TalentModifierType.StatusPower, 20, null),
            ("Тлеющий след", "Горение длится дольше.", TalentModifierType.StatusDuration, 1, null),
            ("Метеоритный пепел", "Метеор накладывает дополнительный стак горения.", TalentModifierType.ApplyBurn, 24, "mage-meteor"),
            ("Медленное горение", "Горение длится дольше и надёжнее.", TalentModifierType.StatusDuration, 2, null),
            ("Взрыв жара", "Атаки сильнее против горящей цели.", TalentModifierType.DamageAgainstBurn, 25, null),
            ("Тепловая волна", "Горящий противник наносит меньше урона.", TalentModifierType.IncomingDamageReduction, 10, null),
            ("Пожар", "Максимальные стаки горения значительно усиливают прямой урон.", TalentModifierType.DamageAgainstBurn, 45, null)
        ]);
        AddSpecialization(nodes, CharacterClass.Mage, CharacterSpecialization.Cryomancer, "cryomancer", [
            ("Ледяная преграда", "Ледяной барьер сильнее снижает урон.", TalentModifierType.IncomingDamageReduction, 12, "mage-ice-barrier"),
            ("Хрупкость", "Оглушённая цель получает больше урона.", TalentModifierType.SkillDamagePercent, 15, null),
            ("Холодная кровь", "Оглушение запускает регенерацию.", TalentModifierType.Regeneration, 3, null),
            ("Раскол", "Урон по оглушённой цели значительно возрастает.", TalentModifierType.SkillDamagePercent, 30, null),
            ("Вечная мерзлота", "Вероятность оглушения ледяных навыков повышена.", TalentModifierType.StunChance, 1800, "mage-ice-barrier"),
            ("Ледяной замок", "Ледяной барьер получает дополнительный шанс оглушения.", TalentModifierType.StunChance, 1200, "mage-ice-barrier"),
            ("Абсолютный ноль", "Ледяной барьер гарантированно оглушает обычных врагов.", TalentModifierType.StunChance, 10000, "mage-ice-barrier")
        ]);
        AddSpecialization(nodes, CharacterClass.Mage, CharacterSpecialization.Arcanist, "arcanist", [
            ("Поток маны", "Навыки расходуют меньше маны.", TalentModifierType.ManaRefund, 2, null),
            ("Резонанс", "Цепная молния возвращает ману.", TalentModifierType.ManaRefund, 4, "mage-chain-lightning"),
            ("Искусное поглощение", "Поглощение жизни лечит эффективнее.", TalentModifierType.HealingPower, 20, "mage-life-drain"),
            ("Расчётливость", "Высокий запас маны усиливает навык.", TalentModifierType.SkillDamagePercent, 18, null),
            ("Нестабильность", "Навыки наносят больше урона ценой запаса маны.", TalentModifierType.SkillDamagePercent, 28, null),
            ("Арканное эхо", "Дорогие навыки сокращают перезарядку.", TalentModifierType.CooldownReduction, 1, null),
            ("Переполнение", "Расход маны запускает регенерацию и усиливает урон.", TalentModifierType.Regeneration, 4, null)
        ]);

        AddSpecialization(nodes, CharacterClass.Archer, CharacterSpecialization.Marksman, "marksman", [
            ("Твёрдая рука", "Прицельный выстрел наносит больше урона.", TalentModifierType.SkillDamagePercent, 15, "archer-aimed-shot"),
            ("Бронебойный наконечник", "Точные навыки сильнее пробивают цель.", TalentModifierType.SkillDamagePercent, 10, "archer-hunters-mark"),
            ("Смертельная метка", "Метка охотника усиливает последующий урон.", TalentModifierType.SkillDamagePercent, 15, "archer-hunters-mark"),
            ("Казнящий выстрел", "Урон повышен по раненой цели.", TalentModifierType.ExecuteDamage, 30, null),
            ("Быстрое продолжение", "Точные выстрелы сокращают перезарядку.", TalentModifierType.CooldownReduction, 1, "archer-aimed-shot"),
            ("Полная концентрация", "Первая атака боя усилена.", TalentModifierType.SkillDamagePercent, 25, null),
            ("Смертельный глаз", "Выстрелы по оглушённой или раненой цели критически усилены.", TalentModifierType.ExecuteDamage, 50, null)
        ]);
        AddSpecialization(nodes, CharacterClass.Archer, CharacterSpecialization.Hunter, "hunter", [
            ("Зазубренный арсенал", "Кровотечение наносит больше урона.", TalentModifierType.StatusPower, 20, null),
            ("Капкан", "Метка охотника может оглушить.", TalentModifierType.StunChance, 1600, "archer-hunters-mark"),
            ("Знание природы", "Регенерация лечит сильнее.", TalentModifierType.HealingPower, 20, null),
            ("Хищник", "Урон по кровоточащей цели повышен.", TalentModifierType.DamageAgainstBleed, 25, null),
            ("Выживальщик", "Защитный выстрел запускает регенерацию.", TalentModifierType.Regeneration, 5, "archer-evasive-shot"),
            ("Преследование", "Атаки по кровоточащей цели сокращают перезарядку.", TalentModifierType.CooldownReduction, 1, null),
            ("Высший хищник", "Контроль цели усиливает весь периодический урон.", TalentModifierType.StatusPower, 45, null)
        ]);
        AddSpecialization(nodes, CharacterClass.Archer, CharacterSpecialization.ShadowRanger, "shadow-ranger", [
            ("Уход в тень", "Ускользающий выстрел сильнее защищает.", TalentModifierType.IncomingDamageReduction, 12, "archer-evasive-shot"),
            ("Теневой порез", "Уклонение подготавливает кровоточащую атаку.", TalentModifierType.ApplyBleed, 20, null),
            ("Невидимое движение", "После защитного навыка повышается уклонение.", TalentModifierType.DodgeChance, 300, "archer-evasive-shot"),
            ("Призрачный шаг", "Уклонение запускает регенерацию.", TalentModifierType.OnDodgeRegeneration, 4, null),
            ("Ночная засада", "Уклонение усиливает следующую атаку.", TalentModifierType.OnDodgeDamage, 35, null),
            ("Танец теней", "Уклонение сокращает перезарядку защитного навыка.", TalentModifierType.CooldownReduction, 1, "archer-evasive-shot"),
            ("Затмение", "Первое уклонение даёт мощное усиление следующей атаки.", TalentModifierType.OnDodgeDamage, 70, null)
        ]);
        return nodes;
    }

    private static void AddWarriorBase(List<TalentDefinition> n)
    {
        n.Add(Stat("war-vitality", CharacterClass.Warrior, "Закалённое тело", "Максимальное здоровье растёт.", "♥", 0, 0, TalentEffectType.Vitality, 1));
        n.Add(Stat("war-armor", CharacterClass.Warrior, "Стальная кожа", "Броня растёт.", "◈", 0, 1, TalentEffectType.Armor, 2));
        n.Add(Stat("war-power", CharacterClass.Warrior, "Мощь авангарда", "Сила растёт.", "⚔", 0, 2, TalentEffectType.Strength, 1));
        n.Add(Base("war-serrated", CharacterClass.Warrior, "Зазубренная сталь", "Рассекающий удар накладывает кровотечение.", "⌁", 1, 0, "war-vitality", new(TalentModifierType.ApplyBleed, 20, "warrior-cleave")));
        n.Add(Base("war-stance", CharacterClass.Warrior, "Защитная стойка", "Стена щитов запускает регенерацию.", "✚", 1, 1, "war-armor", new(TalentModifierType.Regeneration, 4, "warrior-shield-wall")));
        n.Add(Base("war-concussion", CharacterClass.Warrior, "Сотрясение", "Раскол брони может оглушить.", "✦", 1, 2, "war-power", new(TalentModifierType.StunChance, 2500, "warrior-armor-break")));
        n.Add(BaseChoice("war-assault", CharacterClass.Warrior, "Неумолимый натиск", "Натиск становится сильнее.", "◆", 2, 0, "war-serrated", "war-doctrine", new(TalentModifierType.SkillDamagePercent, 25, "PowerStrike")));
        n.Add(BaseChoice("war-defense", CharacterClass.Warrior, "Хладнокровная защита", "Защита запускает регенерацию.", "♜", 2, 2, "war-stance", "war-doctrine", new(TalentModifierType.Regeneration, 4, "Guard")));
    }

    private static void AddMageBase(List<TalentDefinition> n)
    {
        n.Add(Stat("mage-mana", CharacterClass.Mage, "Глубокий источник", "Максимальная мана растёт.", "◉", 0, 0, TalentEffectType.MaxMana, 8));
        n.Add(Stat("mage-intellect", CharacterClass.Mage, "Ясный разум", "Интеллект растёт.", "✧", 0, 1, TalentEffectType.Intelligence, 1));
        n.Add(Stat("mage-ward", CharacterClass.Mage, "Рунный покров", "Броня растёт.", "❄", 0, 2, TalentEffectType.Armor, 2));
        n.Add(Base("mage-kindling", CharacterClass.Mage, "Воспламенение", "Огненная стрела накладывает горение.", "✹", 1, 0, "mage-mana", new(TalentModifierType.ApplyBurn, 18, "mage-firebolt")));
        n.Add(Base("mage-shackles", CharacterClass.Mage, "Ледяные оковы", "Ледяной барьер может оглушить.", "❅", 1, 1, "mage-intellect", new(TalentModifierType.StunChance, 2200, "mage-ice-barrier")));
        n.Add(Base("mage-recovery", CharacterClass.Mage, "Арканное восстановление", "Цепная молния возвращает ману.", "ϟ", 1, 2, "mage-ward", new(TalentModifierType.ManaRefund, 5, "mage-chain-lightning")));
        n.Add(BaseChoice("mage-rhythm", CharacterClass.Mage, "Ритм стихий", "Статусные эффекты сильнее.", "☼", 2, 0, "mage-kindling", "mage-doctrine", new(TalentModifierType.StatusPower, 20)));
        n.Add(BaseChoice("mage-economy", CharacterClass.Mage, "Экономия маны", "Все навыки возвращают немного маны.", "◇", 2, 2, "mage-recovery", "mage-doctrine", new(TalentModifierType.ManaRefund, 2)));
    }

    private static void AddArcherBase(List<TalentDefinition> n)
    {
        n.Add(Stat("archer-dexterity", CharacterClass.Archer, "Верная рука", "Ловкость растёт.", "➶", 0, 0, TalentEffectType.Dexterity, 1));
        n.Add(Stat("archer-dodge", CharacterClass.Archer, "Шаг ветра", "Уклонение растёт.", "➹", 0, 1, TalentEffectType.DodgeChance, 150));
        n.Add(Stat("archer-health", CharacterClass.Archer, "Запас сил", "Максимальное здоровье растёт.", "♥", 0, 2, TalentEffectType.MaxHealth, 8));
        n.Add(Base("archer-barbed", CharacterClass.Archer, "Зазубренная стрела", "Прицельный выстрел накладывает кровотечение.", "⌁", 1, 0, "archer-dexterity", new(TalentModifierType.ApplyBleed, 20, "archer-aimed-shot")));
        n.Add(Base("archer-volley", CharacterClass.Archer, "Прерывающий залп", "Двойной выстрел может оглушить.", "⇶", 1, 1, "archer-dodge", new(TalentModifierType.StunChance, 2000, "archer-double-shot")));
        n.Add(Base("archer-dressing", CharacterClass.Archer, "Полевая перевязка", "Ускользающий выстрел запускает регенерацию.", "✚", 1, 2, "archer-health", new(TalentModifierType.Regeneration, 4, "archer-evasive-shot")));
        n.Add(BaseChoice("archer-aim", CharacterClass.Archer, "Терпеливый прицел", "Первая точная атака сильнее.", "◎", 2, 0, "archer-barbed", "archer-doctrine", new(TalentModifierType.SkillDamagePercent, 25, "archer-aimed-shot")));
        n.Add(BaseChoice("archer-mobile", CharacterClass.Archer, "Бой в движении", "Уклонение усиливает следующую атаку.", "◐", 2, 2, "archer-dressing", "archer-doctrine", new(TalentModifierType.OnDodgeDamage, 30)));
    }

    private static void AddSpecialization(List<TalentDefinition> nodes, CharacterClass characterClass,
        CharacterSpecialization specialization, string prefix,
        (string Name, string Description, TalentModifierType Type, int Value, string? SkillId)[] talents)
    {
        var ids = talents.Select((_, i) => $"{prefix}-{i + 1}").ToArray();
        for (var i = 0; i < talents.Length; i++)
        {
            var tier = i < 3 ? 0 : i < 5 ? 1 : i == 5 ? 2 : 3;
            var column = i < 3 ? i : i < 5 ? (i - 3) * 2 : 1;
            var required = i switch { 3 => ids[0], 4 => ids[2], 5 => null, 6 => ids[5], _ => null };
            var any = i == 5 ? new[] { ids[3], ids[4] } : [];
            var choice = i is 3 or 4 ? $"{prefix}-choice" : null;
            var kind = i == 6 ? TalentKind.Keystone : TalentKind.SkillModifier;
            var maxRank = i < 3 ? 2 : 1;
            var requiredPoints = i switch { < 3 => 0, < 5 => 2, 5 => 4, _ => 7 };
            var t = talents[i];
            nodes.Add(new(ids[i], characterClass, specialization, TalentTreeType.Specialization,
                t.Name, t.Description, i == 6 ? "◆" : "✦", tier, column, maxRank, requiredPoints,
                required is null ? [] : [required], any, choice, kind, null, 0,
                new TalentModifier(t.Type, t.Value, t.SkillId)));
        }
    }

    private static TalentDefinition Stat(string id, CharacterClass c, string name, string description,
        string icon, int tier, int column, TalentEffectType effect, int value) =>
        new(id, c, null, TalentTreeType.Base, name, description, icon, tier, column, 2, 0, [], [], null,
            TalentKind.Attribute, effect, value, new(TalentModifierType.None, 0));

    private static TalentDefinition Base(string id, CharacterClass c, string name, string description,
        string icon, int tier, int column, string required, TalentModifier modifier) =>
        new(id, c, null, TalentTreeType.Base, name, description, icon, tier, column, 1, 0, [required], [], null,
            TalentKind.SkillModifier, null, 0, modifier);

    private static TalentDefinition BaseChoice(string id, CharacterClass c, string name, string description,
        string icon, int tier, int column, string required, string choice, TalentModifier modifier) =>
        new(id, c, null, TalentTreeType.Base, name, description, icon, tier, column, 1, 6, [required], [], choice,
            TalentKind.Passive, null, 0, modifier);
}
