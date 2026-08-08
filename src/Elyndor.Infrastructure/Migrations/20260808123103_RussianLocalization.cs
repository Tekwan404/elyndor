using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elyndor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RussianLocalization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 1 },
                column: "Name",
                value: "Глубина 1");

            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 2 },
                column: "Name",
                value: "Глубина 2");

            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 3 },
                column: "Name",
                value: "Глубина 3");

            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 4 },
                column: "Name",
                value: "Полое сердце");

            migrationBuilder.UpdateData(
                table: "DungeonTemplates",
                keyColumn: "Id",
                keyValue: "sunken-rootvault",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Спуститесь в затопленное святилище, где впервые пустила корни скверна Эйрвуда.", "Затопленный Корневой склеп" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "ashwalker-legguards",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Чешуйчатая защита для коварных горных склонов.", "Поножи пеплохода" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "basalt-helm",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Тёмные пластины защищают от когтей и падающих камней.", "Базальтовый шлем" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "bone-charm",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Мелкие лесные кости, нанизанные на выцветший шнур.", "Костяной оберег" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cindergrip-gauntlets",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Тяжёлые рукавицы для работы с вулканическим железом.", "Пеплохватные рукавицы" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cragstep-boots",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Сапоги с железными носами и зацепами для битого камня.", "Скальные сапоги" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "eirwood-blade",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Зелёная сталь, уравновешенная хранителями Эверфолла.", "Эйрвудский клинок" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "emberguard-mail",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Потемневшие от жара звенья из дозорной башни нагорья.", "Кольчуга Угольной стражи" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hollowroot-heart",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Безмолвный пульс затопленного склепа.", "Сердце Полого Корня" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hunter-bow",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Надёжный лук, подготовленный для лесных троп.", "Охотничий лук" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "iron-ring",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Простой ободок, хранящий упрямую решимость солдата.", "Железное кольцо" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "leather-gloves",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Простые перчатки, укреплённые сосновой смолой.", "Кожаные перчатки" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "mossbound-ring",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Живые волокна обвивают этот древний ободок.", "Замшелое кольцо" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "old-boots",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Стёртые подошвы, пережившие дороги и похуже.", "Старые сапоги" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "patched-jerkin",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Многослойная кожа, пережившая множество охот.", "Латаная куртка" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "rusty-sword",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Старая сталь всё ещё достаточно остра, чтобы начать легенду.", "Ржавый меч" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "scout-hood",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Глубокий капюшон, скрывающий очертания владельца.", "Капюшон разведчика" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "sunstone-pendant",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Тёплый кристалл из святилища на нагорье.", "Подвеска солнечного камня" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "trail-pants",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Бесшумная кожаная одежда для мокрых зарослей.", "Походные штаны" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wisp-lantern",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Пойманный огонёк предупреждает о скрытой опасности.", "Фонарь блуждающего огня" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wooden-staff",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Фокус, вырезанный из упавшей ветви Эйрвуда.", "Деревянный посох" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "ashen-highlands",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Обдуваемые ветром вулканические хребты, где огненные твари рыщут среди разрушенных башен.", "Пепельное нагорье" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "eirwood-forest",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Живой лес со светящимися рощами, затопленными тропами и древними хищниками.", "Эйрвудский лес" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "everfall",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Укреплённый пограничный город, где охотники отдыхают между вылазками.", "Эверфолл" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ash-crawler",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Многоногий падальщик, роющий ходы под тёплым пеплом.", "Пепельный ползун" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ash-wraith",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Последняя ярость того, кого поглотила гора.", "Пепельный призрак" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bark-beetle",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Его панцирь похож на нарост старого дуба.", "Короед" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "basalt-ram",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Его витые рога способны расколоть железный щит.", "Базальтовый баран" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bog-leech",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Раздувшийся паразит, выползший на затопленную тропу.", "Болотная пиявка" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bramble-lynx",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Бесшумный хищник, оплетённый живыми шипами.", "Терновая рысь" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "charred-hound",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Неутомимый зверь, за которым тянется след из сажи и горелых костей.", "Обугленная гончая" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "cinder-bat",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Пещерный охотник, светящийся сквозь трещины в чешуе.", "Зольная летучая мышь" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "cinderhorn-tyrant",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Покрытый шрамами властитель нагорья в короне из вулканического железа.", "Тиран Пепельного Рога" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "crag-marauder",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Изгнанник в трофеях, снятых с погибших путников.", "Скальный мародёр" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "drowned-acolyte",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Служитель святилища, продолжающий песнопение под чёрной водой.", "Утонувший послушник" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "dusk-moth",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Пыльца с его крыльев приглушает любое пламя поблизости.", "Сумеречный мотылёк" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ember-fox",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Искры разлетаются всякий раз, когда её лапы касаются камня.", "Угольная лисица" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "feral-boar",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Его могучие плечи покрыты шрамами и обломками стрел.", "Одичавший кабан" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "firecap-shaman",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Пещерный мистик, черпающий силу из горящих спор.", "Огнегриб-шаман" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "flame-serpent",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Лента живого огня, свернувшаяся под камнями.", "Пламенный змей" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-rat",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Наглый падальщик, в чьей шерсти запутался мох.", "Лесная крыса" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-spider",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Терпеливый охотник, притаившийся среди серебряных нитей.", "Лесной паук" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-wolf",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Поджарый стайный охотник с бледными внимательными глазами.", "Лесной волк" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "greenfang-snake",
                columns: new[] { "Description", "Name" },
                values: new object[] { "После её укуса остаётся запах растёртой хвои.", "Зеленоклыкая змея" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "grove-wisp",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Злобный лесной дух, охраняющий забытое святилище.", "Огонёк рощи" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "hollow-crow",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Чёрная птица, говорящая украденными человеческими голосами.", "Пустотный ворон" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "hollowroot-warden",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Сердце склепа, облачённое в кости своего последнего стража.", "Хранитель Полого Корня" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "lost-poacher",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Сошедший с ума охотник, которому повсюду мерещатся враги.", "Заблудший браконьер" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "magma-toad",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Её горло вспыхивает за миг до огненного плевка.", "Магмовая жаба" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "mire-toad",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Ядовитая тварь с короной из янтарных наростов.", "Трясинная жаба" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "molten-golem",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Древний работник, всё ещё исполняющий приказы исчезнувшей кузницы.", "Расплавленный голем" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "mossback-ancient",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Старший хранитель, вырванный из земли скверной под Эйрвудом.", "Древний Мшистый Хребет" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "obsidian-scorpion",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Чёрный как стекло охотник с раскалённым жалом.", "Обсидиановый скорпион" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "pyre-cultist",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Фанатик в маске, отдающий пламени каждое воспоминание.", "Культист костра" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "rootling",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Разъярённый клубок корней, пробуждённый чужаками.", "Корневик" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "rootvault-sentinel",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Каменный часовой, задушенный бледными корнями.", "Страж Корневого склепа" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "sap-ooze",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Янтарная смола, обретшая голод и медленную волю.", "Смоляная слизь" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "slag-beetle",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Остывающий металл образовал на его спине зубчатый панцирь.", "Шлаковый жук" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "smoke-vulture",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Он кружит над полями сражений, скрываясь в чёрном дыму.", "Дымный стервятник" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "spore-priest",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Грибной оракул, выдыхающий облака лихорадочных видений.", "Жрец спор" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "sulfur-drake",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Молодой дракон, чьё дыхание сначала отравляет, а затем сжигает.", "Серный дракончик" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "thorn-hare",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Пугливый заяц, чья шкура затвердела и покрылась колючками.", "Шипастый заяц" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 1 },
                column: "Name",
                value: "Depth 1");

            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 2 },
                column: "Name",
                value: "Depth 2");

            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 3 },
                column: "Name",
                value: "Depth 3");

            migrationBuilder.UpdateData(
                table: "DungeonStages",
                keyColumns: new[] { "DungeonTemplateId", "StageIndex" },
                keyValues: new object[] { "sunken-rootvault", 4 },
                column: "Name",
                value: "The Hollow Heart");

            migrationBuilder.UpdateData(
                table: "DungeonTemplates",
                keyColumn: "Id",
                keyValue: "sunken-rootvault",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Descend through a drowned shrine where Eirwood's corruption first took root.", "Sunken Rootvault" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "ashwalker-legguards",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Scaled protection for treacherous slopes.", "Ashwalker Legguards" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "basalt-helm",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Dark plates shaped to turn claws and falling stone.", "Basalt Helm" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "bone-charm",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Tiny forest bones threaded on faded cord.", "Bone Charm" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cindergrip-gauntlets",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Heavy gloves built to handle volcanic iron.", "Cindergrip Gauntlets" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cragstep-boots",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Iron-toed boots with grips for broken stone.", "Cragstep Boots" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "eirwood-blade",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Green steel balanced by the wardens of Everfall.", "Eirwood Blade" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "emberguard-mail",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Heat-darkened links from a highland watchtower.", "Emberguard Mail" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hollowroot-heart",
                columns: new[] { "Description", "Name" },
                values: new object[] { "The silent pulse of the drowned vault.", "Hollowroot Heart" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hunter-bow",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A practical bow strung for the forest trail.", "Hunter Bow" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "iron-ring",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A plain band carrying a soldier's stubborn resolve.", "Iron Ring" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "leather-gloves",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Simple gloves hardened with pine resin.", "Leather Gloves" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "mossbound-ring",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Living filaments curl across this ancient band.", "Mossbound Ring" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "old-boots",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Worn soles that have survived worse roads.", "Old Boots" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "patched-jerkin",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Layered hide repaired after many hunts.", "Patched Jerkin" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "rusty-sword",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Old steel, still sharp enough to begin a legend.", "Rusty Sword" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "scout-hood",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A deep hood that breaks the wearer's silhouette.", "Scout Hood" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "sunstone-pendant",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A warm crystal recovered from the highland shrine.", "Sunstone Pendant" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "trail-pants",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Quiet leathers made for wet undergrowth.", "Trail Pants" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wisp-lantern",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A captured glimmer that warns of hidden danger.", "Wisp Lantern" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wooden-staff",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A focus cut from a fallen Eirwood branch.", "Wooden Staff" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "ashen-highlands",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Wind-scoured volcanic ridges where ember beasts stalk ruined watchtowers.", "Ashen Highlands" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "eirwood-forest",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A living woodland of luminous groves, drowned paths and ancient predators.", "Eirwood Forest" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "everfall",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A walled frontier city where hunters recover between expeditions.", "Everfall" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ash-crawler",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A many-legged scavenger burrowing beneath warm ash.", "Ash Crawler" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ash-wraith",
                columns: new[] { "Description", "Name" },
                values: new object[] { "The last fury of someone consumed by the mountain.", "Ash Wraith" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bark-beetle",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Its shell resembles a knot of old oak.", "Bark Beetle" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "basalt-ram",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Its curled horns can splinter an iron shield.", "Basalt Ram" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bog-leech",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A bloated parasite dragged from the flooded trail.", "Bog Leech" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bramble-lynx",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A silent predator wreathed in living thorns.", "Bramble Lynx" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "charred-hound",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A relentless beast trailing soot and burnt bone.", "Charred Hound" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "cinder-bat",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A cave hunter glowing between cracked scales.", "Cinder Bat" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "cinderhorn-tyrant",
                columns: new[] { "Description", "Name" },
                values: new object[] { "The scarred ruler of the highlands, crowned in volcanic iron.", "Cinderhorn Tyrant" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "crag-marauder",
                columns: new[] { "Description", "Name" },
                values: new object[] { "An exile clad in trophies taken from fallen climbers.", "Crag Marauder" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "drowned-acolyte",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A shrine keeper still chanting beneath black water.", "Drowned Acolyte" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "dusk-moth",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Powder from its wings dims every nearby flame.", "Dusk Moth" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ember-fox",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Sparks scatter whenever its paws strike stone.", "Ember Fox" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "feral-boar",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Scars and broken arrows cover its massive shoulders.", "Feral Boar" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "firecap-shaman",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A cave mystic drawing power from burning spores.", "Firecap Shaman" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "flame-serpent",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A ribbon of living fire coiled beneath the rocks.", "Flame Serpent" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-rat",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A bold scavenger with moss tangled in its fur.", "Forest Rat" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-spider",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A patient hunter hanging between silver threads.", "Forest Spider" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-wolf",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A lean pack hunter with pale, watchful eyes.", "Forest Wolf" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "greenfang-snake",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Its bite leaves the scent of crushed pine.", "Greenfang Snake" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "grove-wisp",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A spiteful woodland spirit protecting a forgotten shrine.", "Grove Wisp" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "hollow-crow",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A black bird speaking with stolen human voices.", "Hollow Crow" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "hollowroot-warden",
                columns: new[] { "Description", "Name" },
                values: new object[] { "The heart of the vault wearing the bones of its final guardian.", "Hollowroot Warden" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "lost-poacher",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A forest-maddened hunter who sees enemies everywhere.", "Lost Poacher" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "magma-toad",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Its throat glows moments before it spits flame.", "Magma Toad" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "mire-toad",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A venomous amphibian crowned with amber pustules.", "Mire Toad" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "molten-golem",
                columns: new[] { "Description", "Name" },
                values: new object[] { "An ancient laborer still obeying a vanished forge.", "Molten Golem" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "mossback-ancient",
                columns: new[] { "Description", "Name" },
                values: new object[] { "An elder guardian uprooted by the corruption beneath Eirwood.", "Mossback Ancient" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "obsidian-scorpion",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A glass-black hunter with a molten stinger.", "Obsidian Scorpion" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "pyre-cultist",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A masked zealot feeding every memory to the flame.", "Pyre Cultist" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "rootling",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A furious bundle of roots awakened by trespassers.", "Rootling" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "rootvault-sentinel",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A stone watchman strangled by pale roots.", "Rootvault Sentinel" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "sap-ooze",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Amber resin given hunger and slow intent.", "Sap Ooze" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "slag-beetle",
                columns: new[] { "Description", "Name" },
                values: new object[] { "Cooling metal forms a jagged carapace across its back.", "Slag Beetle" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "smoke-vulture",
                columns: new[] { "Description", "Name" },
                values: new object[] { "It circles battlefields hidden inside black fumes.", "Smoke Vulture" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "spore-priest",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A fungal oracle breathing clouds of fevered visions.", "Spore Priest" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "sulfur-drake",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A young drake whose breath poisons before it burns.", "Sulfur Drake" });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "thorn-hare",
                columns: new[] { "Description", "Name" },
                values: new object[] { "A skittish hare whose hide has hardened into briars.", "Thorn Hare" });
        }
    }
}
