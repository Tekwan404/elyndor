using Elyndor.Domain;
using Microsoft.EntityFrameworkCore;

namespace Elyndor.Infrastructure;

internal static class GameDataSeed
{
    private sealed record MonsterSeed(string Id, string Name, string Description, MonsterRank Rank,
        int Health, int Armor, int Attack, int Experience, int MinGold, int MaxGold);

    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Location>().HasData(
            new Location { Id = GameDataIds.Everfall, Name = "Эверфолл", Description = "Укреплённый пограничный город, где охотники отдыхают между вылазками.", Type = LocationType.City, RecommendedLevelMin = 1, RecommendedLevelMax = 12 },
            new Location { Id = GameDataIds.EirwoodForest, Name = "Эйрвудский лес", Description = "Живой лес со светящимися рощами, затопленными тропами и древними хищниками.", Type = LocationType.CombatZone, RecommendedLevelMin = 1, RecommendedLevelMax = 6 },
            new Location { Id = GameDataIds.AshenHighlands, Name = "Пепельное нагорье", Description = "Обдуваемые ветром вулканические хребты, где огненные твари рыщут среди разрушенных башен.", Type = LocationType.CombatZone, RecommendedLevelMin = 5, RecommendedLevelMax = 12, RequiredBossId = GameDataIds.EirwoodBoss });

        var forest = new[]
        {
            M("forest-rat", "Лесная крыса", "Наглый падальщик, в чьей шерсти запутался мох.", 18, 2, 3, 22, 3, 6),
            M("thorn-hare", "Шипастый заяц", "Пугливый заяц, чья шкура затвердела и покрылась колючками.", 20, 3, 4, 24, 3, 7),
            M("bark-beetle", "Короед", "Его панцирь похож на нарост старого дуба.", 24, 7, 4, 28, 4, 8),
            M("dusk-moth", "Сумеречный мотылёк", "Пыльца с его крыльев приглушает любое пламя поблизости.", 22, 3, 5, 29, 4, 8),
            M("bog-leech", "Болотная пиявка", "Раздувшийся паразит, выползший на затопленную тропу.", 27, 2, 5, 31, 4, 9),
            M("mire-toad", "Трясинная жаба", "Ядовитая тварь с короной из янтарных наростов.", 30, 5, 5, 34, 5, 9),
            M("forest-spider", "Лесной паук", "Терпеливый охотник, притаившийся среди серебряных нитей.", 28, 4, 6, 36, 5, 10),
            M("greenfang-snake", "Зеленоклыкая змея", "После её укуса остаётся запах растёртой хвои.", 29, 4, 7, 38, 5, 11),
            M("rootling", "Корневик", "Разъярённый клубок корней, пробуждённый чужаками.", 35, 8, 6, 42, 6, 12),
            M("hollow-crow", "Пустотный ворон", "Чёрная птица, говорящая украденными человеческими голосами.", 31, 5, 8, 43, 6, 12),
            M("feral-boar", "Одичавший кабан", "Его могучие плечи покрыты шрамами и обломками стрел.", 42, 9, 8, 49, 7, 14),
            M("sap-ooze", "Смоляная слизь", "Янтарная смола, обретшая голод и медленную волю.", 45, 11, 7, 51, 7, 15),
            M("forest-wolf", "Лесной волк", "Поджарый стайный охотник с бледными внимательными глазами.", 40, 7, 9, 52, 8, 15),
            E("lost-poacher", "Заблудший браконьер", "Сошедший с ума охотник, которому повсюду мерещатся враги.", 54, 10, 10, 70, 10, 19),
            E("bramble-lynx", "Терновая рысь", "Бесшумный хищник, оплетённый живыми шипами.", 58, 12, 11, 76, 11, 21),
            E("grove-wisp", "Огонёк рощи", "Злобный лесной дух, охраняющий забытое святилище.", 50, 14, 12, 82, 12, 22)
        };
        var highlands = new[]
        {
            M("ash-crawler", "Пепельный ползун", "Многоногий падальщик, роющий ходы под тёплым пеплом.", 52, 10, 9, 62, 9, 16),
            M("ember-fox", "Угольная лисица", "Искры разлетаются всякий раз, когда её лапы касаются камня.", 55, 9, 11, 66, 10, 17),
            M("cinder-bat", "Зольная летучая мышь", "Пещерный охотник, светящийся сквозь трещины в чешуе.", 57, 10, 11, 68, 10, 18),
            M("basalt-ram", "Базальтовый баран", "Его витые рога способны расколоть железный щит.", 68, 17, 11, 74, 11, 19),
            M("smoke-vulture", "Дымный стервятник", "Он кружит над полями сражений, скрываясь в чёрном дыму.", 62, 12, 13, 76, 11, 20),
            M("slag-beetle", "Шлаковый жук", "Остывающий металл образовал на его спине зубчатый панцирь.", 72, 21, 10, 79, 12, 21),
            M("charred-hound", "Обугленная гончая", "Неутомимый зверь, за которым тянется след из сажи и горелых костей.", 70, 14, 14, 84, 12, 22),
            M("magma-toad", "Магмовая жаба", "Её горло вспыхивает за миг до огненного плевка.", 78, 16, 13, 87, 13, 23),
            M("obsidian-scorpion", "Обсидиановый скорпион", "Чёрный как стекло охотник с раскалённым жалом.", 76, 19, 15, 92, 14, 25),
            M("ash-wraith", "Пепельный призрак", "Последняя ярость того, кого поглотила гора.", 69, 15, 17, 95, 14, 26),
            M("firecap-shaman", "Огнегриб-шаман", "Пещерный мистик, черпающий силу из горящих спор.", 82, 17, 16, 101, 15, 27),
            M("crag-marauder", "Скальный мародёр", "Изгнанник в трофеях, снятых с погибших путников.", 90, 20, 17, 108, 16, 29),
            M("molten-golem", "Расплавленный голем", "Древний работник, всё ещё исполняющий приказы исчезнувшей кузницы.", 105, 27, 15, 116, 18, 31),
            E("flame-serpent", "Пламенный змей", "Лента живого огня, свернувшаяся под камнями.", 96, 21, 19, 132, 20, 35),
            E("pyre-cultist", "Культист костра", "Фанатик в маске, отдающий пламени каждое воспоминание.", 102, 23, 20, 140, 21, 37),
            E("sulfur-drake", "Серный дракончик", "Молодой дракон, чьё дыхание сначала отравляет, а затем сжигает.", 118, 26, 21, 152, 23, 40)
        };
        var bosses = new[]
        {
            B(GameDataIds.EirwoodBoss, "Древний Мшистый Хребет", "Старший хранитель, вырванный из земли скверной под Эйрвудом.", 175, 20, 14, 280, 45, 65),
            B(GameDataIds.HighlandsBoss, "Тиран Пепельного Рога", "Покрытый шрамами властитель нагорья в короне из вулканического железа.", 330, 32, 24, 520, 90, 130)
        };
        var dungeonMonsters = new[]
        {
            E("rootvault-sentinel", "Страж Корневого склепа", "Каменный часовой, задушенный бледными корнями.", 90, 20, 15, 110, 16, 28),
            E("drowned-acolyte", "Утонувший послушник", "Служитель святилища, продолжающий песнопение под чёрной водой.", 100, 18, 17, 125, 18, 31),
            E("spore-priest", "Жрец спор", "Грибной оракул, выдыхающий облака лихорадочных видений.", 115, 22, 19, 145, 21, 35),
            new MonsterSeed("hollowroot-warden", "Хранитель Полого Корня", "Сердце склепа, облачённое в кости своего последнего стража.", MonsterRank.DungeonBoss, 285, 30, 23, 480, 75, 110)
        };
        var allMonsters = forest.Concat(highlands).Concat(bosses).Concat(dungeonMonsters).ToArray();
        modelBuilder.Entity<MonsterTemplate>().HasData(allMonsters.Select(x => new MonsterTemplate
        {
            Id = x.Id, Name = x.Name, Description = x.Description, Rank = x.Rank, MaxHealth = x.Health,
            Armor = x.Armor, AttackPower = x.Attack, ExperienceReward = x.Experience,
            MinGoldReward = x.MinGold, MaxGoldReward = x.MaxGold
        }));

        modelBuilder.Entity<LocationMonster>().HasData(
            forest.Select((x, i) => new LocationMonster { LocationId = GameDataIds.EirwoodForest, MonsterTemplateId = x.Id, Weight = x.Rank == MonsterRank.Elite ? 3 : 10 })
                .Concat(highlands.Select((x, i) => new LocationMonster { LocationId = GameDataIds.AshenHighlands, MonsterTemplateId = x.Id, Weight = x.Rank == MonsterRank.Elite ? 3 : 10 }))
                .Concat(new[]
                {
                    new LocationMonster { LocationId = GameDataIds.EirwoodForest, MonsterTemplateId = GameDataIds.EirwoodBoss, Weight = 0 },
                    new LocationMonster { LocationId = GameDataIds.AshenHighlands, MonsterTemplateId = GameDataIds.HighlandsBoss, Weight = 0 }
                }));

        var items = new[]
        {
            I("rusty-sword", "Ржавый меч", "Старая сталь всё ещё достаточно остра, чтобы начать легенду.", ItemType.Sword, EquipmentSlot.Weapon, 5, 0),
            I("eirwood-blade", "Эйрвудский клинок", "Зелёная сталь, уравновешенная хранителями Эверфолла.", ItemType.Sword, EquipmentSlot.Weapon, 11, 1),
            I("wooden-staff", "Деревянный посох", "Фокус, вырезанный из упавшей ветви Эйрвуда.", ItemType.Staff, EquipmentSlot.Weapon, 5, 0),
            I("hunter-bow", "Охотничий лук", "Надёжный лук, подготовленный для лесных троп.", ItemType.Bow, EquipmentSlot.Weapon, 5, 0),
            I("scout-hood", "Капюшон разведчика", "Глубокий капюшон, скрывающий очертания владельца.", ItemType.Helmet, EquipmentSlot.Helmet, 0, 3),
            I("basalt-helm", "Базальтовый шлем", "Тёмные пластины защищают от когтей и падающих камней.", ItemType.Helmet, EquipmentSlot.Helmet, 1, 8),
            I("patched-jerkin", "Латаная куртка", "Многослойная кожа, пережившая множество охот.", ItemType.Chest, EquipmentSlot.Chest, 0, 5),
            I("emberguard-mail", "Кольчуга Угольной стражи", "Потемневшие от жара звенья из дозорной башни нагорья.", ItemType.Chest, EquipmentSlot.Chest, 1, 13),
            I("leather-gloves", "Кожаные перчатки", "Простые перчатки, укреплённые сосновой смолой.", ItemType.Gloves, EquipmentSlot.Gloves, 1, 2),
            I("cindergrip-gauntlets", "Пеплохватные рукавицы", "Тяжёлые рукавицы для работы с вулканическим железом.", ItemType.Gloves, EquipmentSlot.Gloves, 3, 6),
            I("trail-pants", "Походные штаны", "Бесшумная кожаная одежда для мокрых зарослей.", ItemType.Pants, EquipmentSlot.Pants, 0, 3),
            I("ashwalker-legguards", "Поножи пеплохода", "Чешуйчатая защита для коварных горных склонов.", ItemType.Pants, EquipmentSlot.Pants, 1, 8),
            I("old-boots", "Старые сапоги", "Стёртые подошвы, пережившие дороги и похуже.", ItemType.Boots, EquipmentSlot.Boots, 0, 2),
            I("cragstep-boots", "Скальные сапоги", "Сапоги с железными носами и зацепами для битого камня.", ItemType.Boots, EquipmentSlot.Boots, 1, 6),
            I("iron-ring", "Железное кольцо", "Простой ободок, хранящий упрямую решимость солдата.", ItemType.Ring, EquipmentSlot.Ring, 1, 1),
            I("mossbound-ring", "Замшелое кольцо", "Живые волокна обвивают этот древний ободок.", ItemType.Ring, EquipmentSlot.Ring, 4, 3),
            I("bone-charm", "Костяной оберег", "Мелкие лесные кости, нанизанные на выцветший шнур.", ItemType.Amulet, EquipmentSlot.Amulet, 2, 1),
            I("sunstone-pendant", "Подвеска солнечного камня", "Тёплый кристалл из святилища на нагорье.", ItemType.Amulet, EquipmentSlot.Amulet, 5, 3),
            I("wisp-lantern", "Фонарь блуждающего огня", "Пойманный огонёк предупреждает о скрытой опасности.", ItemType.Artifact, EquipmentSlot.Artifact, 3, 2),
            I("hollowroot-heart", "Сердце Полого Корня", "Безмолвный пульс затопленного склепа.", ItemType.Artifact, EquipmentSlot.Artifact, 8, 7)
        };
        modelBuilder.Entity<ItemTemplate>().HasData(items.Select(x => new ItemTemplate
        {
            Id = x.Id, Name = x.Name, Description = x.Description, Type = x.Type, Slot = x.Slot,
            BaseAttackPower = x.Attack, BaseArmor = x.Armor, BaseHealth = x.Armor * 2
        }));

        var legacyLoot = new[]
        {
            new LootEntry { Id = 1, MonsterTemplateId = "forest-rat", ItemTemplateId = "iron-ring", ChanceBasisPoints = 900 },
            new LootEntry { Id = 2, MonsterTemplateId = "forest-rat", ItemTemplateId = "old-boots", ChanceBasisPoints = 1_500 },
            new LootEntry { Id = 3, MonsterTemplateId = "forest-wolf", ItemTemplateId = "rusty-sword", ChanceBasisPoints = 1_300 },
            new LootEntry { Id = 4, MonsterTemplateId = "forest-wolf", ItemTemplateId = "hunter-bow", ChanceBasisPoints = 1_100 },
            new LootEntry { Id = 5, MonsterTemplateId = "forest-spider", ItemTemplateId = "wooden-staff", ChanceBasisPoints = 1_200 },
            new LootEntry { Id = 6, MonsterTemplateId = "forest-spider", ItemTemplateId = "leather-gloves", ChanceBasisPoints = 1_500 }
        };
        var expandedLoot = allMonsters.Select((monster, index) => new LootEntry
        {
            Id = index + 100, MonsterTemplateId = monster.Id,
            ItemTemplateId = items[index % items.Length].Id,
            ChanceBasisPoints = monster.Rank switch
            {
                MonsterRank.Common => 1_700,
                MonsterRank.Elite => 2_800,
                MonsterRank.Boss => 10_000,
                MonsterRank.DungeonBoss => 10_000,
                _ => 1_000
            }
        });
        modelBuilder.Entity<LootEntry>().HasData(legacyLoot.Concat(expandedLoot));

        modelBuilder.Entity<SkillTemplate>().HasData(
            S("warrior-cleave", CharacterClass.Warrior, "Рассекающий удар", "Тяжёлый взмах наносит 130% урона.", "⚔", 1, 1, 130, 0, 100, 0, 0, 1),
            S("warrior-shield-wall", CharacterClass.Warrior, "Стена щитов", "Наносит 70% урона и снижает ответный урон на 60%.", "◈", 1, 2, 70, 0, 40, 0, 0, 2),
            S("warrior-armor-break", CharacterClass.Warrior, "Раскол брони", "Наносит 165% урона и игнорирует половину брони.", "✦", 3, 3, 165, 50, 100, 0, 0, 2),
            S("warrior-second-wind", CharacterClass.Warrior, "Второе дыхание", "Наносит 80% урона и восстанавливает 20% здоровья.", "✚", 5, 4, 80, 0, 80, 20, 0, 3),
            S("warrior-crushing-blow", CharacterClass.Warrior, "Сокрушающий удар", "Наносит 240% урона, но может промахнуться.", "◆", 8, 5, 240, 20, 100, 0, 2_000, 3),

            S("mage-firebolt", CharacterClass.Mage, "Огненная стрела", "Наносит 140% урона и игнорирует 30% брони.", "✹", 1, 1, 140, 30, 100, 0, 0, 1, 8),
            S("mage-ice-barrier", CharacterClass.Mage, "Ледяной барьер", "Наносит 65% урона и снижает ответный урон на 65%.", "❄", 1, 2, 65, 0, 35, 0, 0, 2, 10),
            S("mage-chain-lightning", CharacterClass.Mage, "Цепная молния", "Наносит 180% урона, пробивая 40% брони.", "ϟ", 3, 3, 180, 40, 100, 0, 0, 2, 16),
            S("mage-life-drain", CharacterClass.Mage, "Поглощение жизни", "Наносит 115% урона и восстанавливает 25% здоровья.", "☽", 5, 4, 115, 25, 100, 25, 0, 3, 18),
            S("mage-meteor", CharacterClass.Mage, "Метеор", "Наносит 270% урона, но требует точного расчёта.", "☄", 8, 5, 270, 50, 100, 0, 2_500, 3, 26),

            S("archer-aimed-shot", CharacterClass.Archer, "Прицельный выстрел", "Наносит 135% урона и игнорирует 35% брони.", "➶", 1, 1, 135, 35, 100, 0, 0, 1),
            S("archer-evasive-shot", CharacterClass.Archer, "Ускользающий выстрел", "Наносит 80% урона и снижает ответный урон на 70%.", "➹", 1, 2, 80, 0, 30, 0, 0, 2),
            S("archer-double-shot", CharacterClass.Archer, "Двойной выстрел", "Две быстрые стрелы наносят 175% урона.", "⇶", 3, 3, 175, 15, 100, 0, 0, 2),
            S("archer-hunters-mark", CharacterClass.Archer, "Метка охотника", "Точный выстрел наносит 205% урона сквозь броню.", "◎", 5, 4, 205, 60, 100, 0, 0, 3),
            S("archer-arrow-rain", CharacterClass.Archer, "Ливень стрел", "Наносит 250% урона, но часть стрел может пройти мимо.", "↟", 8, 5, 250, 25, 100, 0, 2_000, 3));

        modelBuilder.Entity<DungeonTemplate>().HasData(new DungeonTemplate
        {
            Id = GameDataIds.SunkenRootvault, Name = "Затопленный Корневой склеп",
            Description = "Спуститесь в затопленное святилище, где впервые пустила корни скверна Эйрвуда.",
            RecommendedLevel = 5, RequiredBossId = GameDataIds.EirwoodBoss
        });
        modelBuilder.Entity<DungeonStage>().HasData(dungeonMonsters.Select((x, i) => new DungeonStage
        {
            DungeonTemplateId = GameDataIds.SunkenRootvault, StageIndex = i + 1,
            Name = i == dungeonMonsters.Length - 1 ? "Полое сердце" : $"Глубина {i + 1}", MonsterTemplateId = x.Id
        }));
    }

    private static MonsterSeed M(string id, string name, string description, int hp, int armor, int attack, int xp, int minGold, int maxGold) =>
        new(id, name, description, MonsterRank.Common, hp, armor, attack, xp, minGold, maxGold);
    private static MonsterSeed E(string id, string name, string description, int hp, int armor, int attack, int xp, int minGold, int maxGold) =>
        new(id, name, description, MonsterRank.Elite, hp, armor, attack, xp, minGold, maxGold);
    private static MonsterSeed B(string id, string name, string description, int hp, int armor, int attack, int xp, int minGold, int maxGold) =>
        new(id, name, description, MonsterRank.Boss, hp, armor, attack, xp, minGold, maxGold);
    private static (string Id, string Name, string Description, ItemType Type, EquipmentSlot Slot, int Attack, int Armor) I(
        string id, string name, string description, ItemType type, EquipmentSlot slot, int attack, int armor) =>
        (id, name, description, type, slot, attack, armor);

    private static SkillTemplate S(string id, CharacterClass characterClass, string name, string description,
        string icon, int unlockLevel, int sortOrder, int damagePercent, int armorPenetrationPercent,
        int incomingDamagePercent, int healingPercent, int missChanceBasisPoints, int cooldownTurns, int manaCost = 0) => new()
        {
            Id = id, Class = characterClass, Name = name, Description = description, Icon = icon,
            UnlockLevel = unlockLevel, SortOrder = sortOrder, DamagePercent = damagePercent,
            ArmorPenetrationPercent = armorPenetrationPercent, IncomingDamagePercent = incomingDamagePercent,
            HealingPercent = healingPercent, MissChanceBasisPoints = missChanceBasisPoints,
            CooldownTurns = cooldownTurns, ManaCost = manaCost
        };
}
