using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Elyndor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PveContentExpansion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "MonsterTemplates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Rank",
                table: "MonsterTemplates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RequiredBossId",
                table: "Locations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ItemTemplates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "DungeonRunId",
                table: "Encounters",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentHealth",
                table: "Characters",
                type: "integer",
                nullable: false,
                defaultValue: 50);

            migrationBuilder.CreateTable(
                name: "CharacterLocationProgress",
                columns: table => new
                {
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    LocationId = table.Column<string>(type: "character varying(64)", nullable: false),
                    Victories = table.Column<int>(type: "integer", nullable: false),
                    BossDefeated = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterLocationProgress", x => new { x.CharacterId, x.LocationId });
                    table.ForeignKey(
                        name: "FK_CharacterLocationProgress_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterLocationProgress_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DungeonTemplates",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    RecommendedLevel = table.Column<int>(type: "integer", nullable: false),
                    RequiredBossId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DungeonTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DungeonRuns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    DungeonTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    CurrentStageIndex = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DungeonRuns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DungeonRuns_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DungeonRuns_DungeonTemplates_DungeonTemplateId",
                        column: x => x.DungeonTemplateId,
                        principalTable: "DungeonTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DungeonStages",
                columns: table => new
                {
                    DungeonTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    StageIndex = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MonsterTemplateId = table.Column<string>(type: "character varying(64)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DungeonStages", x => new { x.DungeonTemplateId, x.StageIndex });
                    table.ForeignKey(
                        name: "FK_DungeonStages_DungeonTemplates_DungeonTemplateId",
                        column: x => x.DungeonTemplateId,
                        principalTable: "DungeonTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DungeonStages_MonsterTemplates_MonsterTemplateId",
                        column: x => x.MonsterTemplateId,
                        principalTable: "MonsterTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "DungeonTemplates",
                columns: new[] { "Id", "Description", "Name", "RecommendedLevel", "RequiredBossId" },
                values: new object[] { "sunken-rootvault", "Descend through a drowned shrine where Eirwood's corruption first took root.", "Sunken Rootvault", 5, "mossback-ancient" });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hunter-bow",
                columns: new[] { "BaseAttackPower", "Description" },
                values: new object[] { 5, "A practical bow strung for the forest trail." });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "iron-ring",
                columns: new[] { "Description", "Slot", "Type" },
                values: new object[] { "A plain band carrying a soldier's stubborn resolve.", 6, 8 });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "leather-gloves",
                columns: new[] { "BaseAttackPower", "Description", "Slot", "Type" },
                values: new object[] { 1, "Simple gloves hardened with pine resin.", 3, 5 });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "old-boots",
                columns: new[] { "Description", "Slot", "Type" },
                values: new object[] { "Worn soles that have survived worse roads.", 5, 7 });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "rusty-sword",
                columns: new[] { "BaseAttackPower", "Description" },
                values: new object[] { 5, "Old steel, still sharp enough to begin a legend." });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wooden-staff",
                columns: new[] { "BaseAttackPower", "Description" },
                values: new object[] { 5, "A focus cut from a fallen Eirwood branch." });

            migrationBuilder.InsertData(
                table: "ItemTemplates",
                columns: new[] { "Id", "BaseArmor", "BaseAttackPower", "Description", "Name", "Slot", "Type" },
                values: new object[,]
                {
                    { "ashwalker-legguards", 8, 1, "Scaled protection for treacherous slopes.", "Ashwalker Legguards", 4, 6 },
                    { "basalt-helm", 8, 1, "Dark plates shaped to turn claws and falling stone.", "Basalt Helm", 1, 3 },
                    { "bone-charm", 1, 2, "Tiny forest bones threaded on faded cord.", "Bone Charm", 7, 9 },
                    { "cindergrip-gauntlets", 6, 3, "Heavy gloves built to handle volcanic iron.", "Cindergrip Gauntlets", 3, 5 },
                    { "cragstep-boots", 6, 1, "Iron-toed boots with grips for broken stone.", "Cragstep Boots", 5, 7 },
                    { "eirwood-blade", 1, 11, "Green steel balanced by the wardens of Everfall.", "Eirwood Blade", 0, 0 },
                    { "emberguard-mail", 13, 1, "Heat-darkened links from a highland watchtower.", "Emberguard Mail", 2, 4 },
                    { "hollowroot-heart", 7, 8, "The silent pulse of the drowned vault.", "Hollowroot Heart", 8, 10 },
                    { "mossbound-ring", 3, 4, "Living filaments curl across this ancient band.", "Mossbound Ring", 6, 8 },
                    { "patched-jerkin", 5, 0, "Layered hide repaired after many hunts.", "Patched Jerkin", 2, 4 },
                    { "scout-hood", 3, 0, "A deep hood that breaks the wearer's silhouette.", "Scout Hood", 1, 3 },
                    { "sunstone-pendant", 3, 5, "A warm crystal recovered from the highland shrine.", "Sunstone Pendant", 7, 9 },
                    { "trail-pants", 3, 0, "Quiet leathers made for wet undergrowth.", "Trail Pants", 4, 6 },
                    { "wisp-lantern", 2, 3, "A captured glimmer that warns of hidden danger.", "Wisp Lantern", 8, 10 }
                });

            migrationBuilder.UpdateData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "forest-rat" },
                column: "Weight",
                value: 10);

            migrationBuilder.UpdateData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "forest-spider" },
                column: "Weight",
                value: 10);

            migrationBuilder.UpdateData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "forest-wolf" },
                column: "Weight",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "eirwood-forest",
                columns: new[] { "Description", "RecommendedLevelMax", "RequiredBossId" },
                values: new object[] { "A living woodland of luminous groves, drowned paths and ancient predators.", 6, null });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "everfall",
                columns: new[] { "Description", "RecommendedLevelMax", "RequiredBossId" },
                values: new object[] { "A walled frontier city where hunters recover between expeditions.", 12, null });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "Description", "Name", "RecommendedLevelMax", "RecommendedLevelMin", "RequiredBossId", "Type" },
                values: new object[] { "ashen-highlands", "Wind-scoured volcanic ridges where ember beasts stalk ruined watchtowers.", "Ashen Highlands", 12, 5, "mossback-ancient", 1 });

            migrationBuilder.InsertData(
                table: "LootEntries",
                columns: new[] { "Id", "ChanceBasisPoints", "ItemTemplateId", "MonsterTemplateId" },
                values: new object[,]
                {
                    { 100, 1700, "rusty-sword", "forest-rat" },
                    { 112, 1700, "old-boots", "forest-wolf" }
                });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-rat",
                columns: new[] { "Description", "Rank" },
                values: new object[] { "A bold scavenger with moss tangled in its fur.", 0 });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-spider",
                columns: new[] { "Armor", "AttackPower", "Description", "ExperienceReward", "MaxGoldReward", "MaxHealth", "MinGoldReward", "Rank" },
                values: new object[] { 4, 6, "A patient hunter hanging between silver threads.", 36, 10, 28, 5, 0 });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-wolf",
                columns: new[] { "Armor", "AttackPower", "Description", "ExperienceReward", "MaxGoldReward", "MaxHealth", "MinGoldReward", "Rank" },
                values: new object[] { 7, 9, "A lean pack hunter with pale, watchful eyes.", 52, 15, 40, 8, 0 });

            migrationBuilder.InsertData(
                table: "MonsterTemplates",
                columns: new[] { "Id", "Armor", "AttackPower", "Description", "ExperienceReward", "MaxGoldReward", "MaxHealth", "MinGoldReward", "Name", "Rank" },
                values: new object[,]
                {
                    { "ash-crawler", 10, 9, "A many-legged scavenger burrowing beneath warm ash.", 62, 16, 52, 9, "Ash Crawler", 0 },
                    { "ash-wraith", 15, 17, "The last fury of someone consumed by the mountain.", 95, 26, 69, 14, "Ash Wraith", 0 },
                    { "bark-beetle", 7, 4, "Its shell resembles a knot of old oak.", 28, 8, 24, 4, "Bark Beetle", 0 },
                    { "basalt-ram", 17, 11, "Its curled horns can splinter an iron shield.", 74, 19, 68, 11, "Basalt Ram", 0 },
                    { "bog-leech", 2, 5, "A bloated parasite dragged from the flooded trail.", 31, 9, 27, 4, "Bog Leech", 0 },
                    { "bramble-lynx", 12, 11, "A silent predator wreathed in living thorns.", 76, 21, 58, 11, "Bramble Lynx", 1 },
                    { "charred-hound", 14, 14, "A relentless beast trailing soot and burnt bone.", 84, 22, 70, 12, "Charred Hound", 0 },
                    { "cinder-bat", 10, 11, "A cave hunter glowing between cracked scales.", 68, 18, 57, 10, "Cinder Bat", 0 },
                    { "cinderhorn-tyrant", 32, 24, "The scarred ruler of the highlands, crowned in volcanic iron.", 520, 130, 330, 90, "Cinderhorn Tyrant", 2 },
                    { "crag-marauder", 20, 17, "An exile clad in trophies taken from fallen climbers.", 108, 29, 90, 16, "Crag Marauder", 0 },
                    { "drowned-acolyte", 18, 17, "A shrine keeper still chanting beneath black water.", 125, 31, 100, 18, "Drowned Acolyte", 1 },
                    { "dusk-moth", 3, 5, "Powder from its wings dims every nearby flame.", 29, 8, 22, 4, "Dusk Moth", 0 },
                    { "ember-fox", 9, 11, "Sparks scatter whenever its paws strike stone.", 66, 17, 55, 10, "Ember Fox", 0 },
                    { "feral-boar", 9, 8, "Scars and broken arrows cover its massive shoulders.", 49, 14, 42, 7, "Feral Boar", 0 },
                    { "firecap-shaman", 17, 16, "A cave mystic drawing power from burning spores.", 101, 27, 82, 15, "Firecap Shaman", 0 },
                    { "flame-serpent", 21, 19, "A ribbon of living fire coiled beneath the rocks.", 132, 35, 96, 20, "Flame Serpent", 1 },
                    { "greenfang-snake", 4, 7, "Its bite leaves the scent of crushed pine.", 38, 11, 29, 5, "Greenfang Snake", 0 },
                    { "grove-wisp", 14, 12, "A spiteful woodland spirit protecting a forgotten shrine.", 82, 22, 50, 12, "Grove Wisp", 1 },
                    { "hollow-crow", 5, 8, "A black bird speaking with stolen human voices.", 43, 12, 31, 6, "Hollow Crow", 0 },
                    { "hollowroot-warden", 30, 23, "The heart of the vault wearing the bones of its final guardian.", 480, 110, 285, 75, "Hollowroot Warden", 3 },
                    { "lost-poacher", 10, 10, "A forest-maddened hunter who sees enemies everywhere.", 70, 19, 54, 10, "Lost Poacher", 1 },
                    { "magma-toad", 16, 13, "Its throat glows moments before it spits flame.", 87, 23, 78, 13, "Magma Toad", 0 },
                    { "mire-toad", 5, 5, "A venomous amphibian crowned with amber pustules.", 34, 9, 30, 5, "Mire Toad", 0 },
                    { "molten-golem", 27, 15, "An ancient laborer still obeying a vanished forge.", 116, 31, 105, 18, "Molten Golem", 0 },
                    { "mossback-ancient", 20, 14, "An elder guardian uprooted by the corruption beneath Eirwood.", 280, 65, 175, 45, "Mossback Ancient", 2 },
                    { "obsidian-scorpion", 19, 15, "A glass-black hunter with a molten stinger.", 92, 25, 76, 14, "Obsidian Scorpion", 0 },
                    { "pyre-cultist", 23, 20, "A masked zealot feeding every memory to the flame.", 140, 37, 102, 21, "Pyre Cultist", 1 },
                    { "rootling", 8, 6, "A furious bundle of roots awakened by trespassers.", 42, 12, 35, 6, "Rootling", 0 },
                    { "rootvault-sentinel", 20, 15, "A stone watchman strangled by pale roots.", 110, 28, 90, 16, "Rootvault Sentinel", 1 },
                    { "sap-ooze", 11, 7, "Amber resin given hunger and slow intent.", 51, 15, 45, 7, "Sap Ooze", 0 },
                    { "slag-beetle", 21, 10, "Cooling metal forms a jagged carapace across its back.", 79, 21, 72, 12, "Slag Beetle", 0 },
                    { "smoke-vulture", 12, 13, "It circles battlefields hidden inside black fumes.", 76, 20, 62, 11, "Smoke Vulture", 0 },
                    { "spore-priest", 22, 19, "A fungal oracle breathing clouds of fevered visions.", 145, 35, 115, 21, "Spore Priest", 1 },
                    { "sulfur-drake", 26, 21, "A young drake whose breath poisons before it burns.", 152, 40, 118, 23, "Sulfur Drake", 1 },
                    { "thorn-hare", 3, 4, "A skittish hare whose hide has hardened into briars.", 24, 7, 20, 3, "Thorn Hare", 0 }
                });

            migrationBuilder.InsertData(
                table: "DungeonStages",
                columns: new[] { "DungeonTemplateId", "StageIndex", "MonsterTemplateId", "Name" },
                values: new object[,]
                {
                    { "sunken-rootvault", 1, "rootvault-sentinel", "Depth 1" },
                    { "sunken-rootvault", 2, "drowned-acolyte", "Depth 2" },
                    { "sunken-rootvault", 3, "spore-priest", "Depth 3" },
                    { "sunken-rootvault", 4, "hollowroot-warden", "The Hollow Heart" }
                });

            migrationBuilder.InsertData(
                table: "LocationMonsters",
                columns: new[] { "LocationId", "MonsterTemplateId", "Weight" },
                values: new object[,]
                {
                    { "ashen-highlands", "ash-crawler", 10 },
                    { "ashen-highlands", "ash-wraith", 10 },
                    { "ashen-highlands", "basalt-ram", 10 },
                    { "ashen-highlands", "charred-hound", 10 },
                    { "ashen-highlands", "cinder-bat", 10 },
                    { "ashen-highlands", "cinderhorn-tyrant", 0 },
                    { "ashen-highlands", "crag-marauder", 10 },
                    { "ashen-highlands", "ember-fox", 10 },
                    { "ashen-highlands", "firecap-shaman", 10 },
                    { "ashen-highlands", "flame-serpent", 3 },
                    { "ashen-highlands", "magma-toad", 10 },
                    { "ashen-highlands", "molten-golem", 10 },
                    { "ashen-highlands", "obsidian-scorpion", 10 },
                    { "ashen-highlands", "pyre-cultist", 3 },
                    { "ashen-highlands", "slag-beetle", 10 },
                    { "ashen-highlands", "smoke-vulture", 10 },
                    { "ashen-highlands", "sulfur-drake", 3 },
                    { "eirwood-forest", "bark-beetle", 10 },
                    { "eirwood-forest", "bog-leech", 10 },
                    { "eirwood-forest", "bramble-lynx", 3 },
                    { "eirwood-forest", "dusk-moth", 10 },
                    { "eirwood-forest", "feral-boar", 10 },
                    { "eirwood-forest", "greenfang-snake", 10 },
                    { "eirwood-forest", "grove-wisp", 3 },
                    { "eirwood-forest", "hollow-crow", 10 },
                    { "eirwood-forest", "lost-poacher", 3 },
                    { "eirwood-forest", "mire-toad", 10 },
                    { "eirwood-forest", "mossback-ancient", 0 },
                    { "eirwood-forest", "rootling", 10 },
                    { "eirwood-forest", "sap-ooze", 10 },
                    { "eirwood-forest", "thorn-hare", 10 }
                });

            migrationBuilder.InsertData(
                table: "LootEntries",
                columns: new[] { "Id", "ChanceBasisPoints", "ItemTemplateId", "MonsterTemplateId" },
                values: new object[,]
                {
                    { 101, 1700, "eirwood-blade", "thorn-hare" },
                    { 102, 1700, "wooden-staff", "bark-beetle" },
                    { 103, 1700, "hunter-bow", "dusk-moth" },
                    { 104, 1700, "scout-hood", "bog-leech" },
                    { 105, 1700, "basalt-helm", "mire-toad" },
                    { 106, 1700, "patched-jerkin", "forest-spider" },
                    { 107, 1700, "emberguard-mail", "greenfang-snake" },
                    { 108, 1700, "leather-gloves", "rootling" },
                    { 109, 1700, "cindergrip-gauntlets", "hollow-crow" },
                    { 110, 1700, "trail-pants", "feral-boar" },
                    { 111, 1700, "ashwalker-legguards", "sap-ooze" },
                    { 113, 2800, "cragstep-boots", "lost-poacher" },
                    { 114, 2800, "iron-ring", "bramble-lynx" },
                    { 115, 2800, "mossbound-ring", "grove-wisp" },
                    { 116, 1700, "bone-charm", "ash-crawler" },
                    { 117, 1700, "sunstone-pendant", "ember-fox" },
                    { 118, 1700, "wisp-lantern", "cinder-bat" },
                    { 119, 1700, "hollowroot-heart", "basalt-ram" },
                    { 120, 1700, "rusty-sword", "smoke-vulture" },
                    { 121, 1700, "eirwood-blade", "slag-beetle" },
                    { 122, 1700, "wooden-staff", "charred-hound" },
                    { 123, 1700, "hunter-bow", "magma-toad" },
                    { 124, 1700, "scout-hood", "obsidian-scorpion" },
                    { 125, 1700, "basalt-helm", "ash-wraith" },
                    { 126, 1700, "patched-jerkin", "firecap-shaman" },
                    { 127, 1700, "emberguard-mail", "crag-marauder" },
                    { 128, 1700, "leather-gloves", "molten-golem" },
                    { 129, 2800, "cindergrip-gauntlets", "flame-serpent" },
                    { 130, 2800, "trail-pants", "pyre-cultist" },
                    { 131, 2800, "ashwalker-legguards", "sulfur-drake" },
                    { 132, 10000, "old-boots", "mossback-ancient" },
                    { 133, 10000, "cragstep-boots", "cinderhorn-tyrant" },
                    { 134, 2800, "iron-ring", "rootvault-sentinel" },
                    { 135, 2800, "mossbound-ring", "drowned-acolyte" },
                    { 136, 2800, "bone-charm", "spore-priest" },
                    { 137, 10000, "sunstone-pendant", "hollowroot-warden" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_DungeonRunId",
                table: "Encounters",
                column: "DungeonRunId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterLocationProgress_LocationId",
                table: "CharacterLocationProgress",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_DungeonRuns_CharacterId_Status",
                table: "DungeonRuns",
                columns: new[] { "CharacterId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_DungeonRuns_DungeonTemplateId",
                table: "DungeonRuns",
                column: "DungeonTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_DungeonStages_MonsterTemplateId",
                table: "DungeonStages",
                column: "MonsterTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Encounters_DungeonRuns_DungeonRunId",
                table: "Encounters",
                column: "DungeonRunId",
                principalTable: "DungeonRuns",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Encounters_DungeonRuns_DungeonRunId",
                table: "Encounters");

            migrationBuilder.DropTable(
                name: "CharacterLocationProgress");

            migrationBuilder.DropTable(
                name: "DungeonRuns");

            migrationBuilder.DropTable(
                name: "DungeonStages");

            migrationBuilder.DropTable(
                name: "DungeonTemplates");

            migrationBuilder.DropIndex(
                name: "IX_Encounters_DungeonRunId",
                table: "Encounters");

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "ash-crawler" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "ash-wraith" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "basalt-ram" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "charred-hound" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "cinder-bat" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "cinderhorn-tyrant" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "crag-marauder" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "ember-fox" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "firecap-shaman" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "flame-serpent" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "magma-toad" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "molten-golem" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "obsidian-scorpion" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "pyre-cultist" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "slag-beetle" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "smoke-vulture" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "ashen-highlands", "sulfur-drake" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "bark-beetle" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "bog-leech" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "bramble-lynx" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "dusk-moth" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "feral-boar" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "greenfang-snake" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "grove-wisp" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "hollow-crow" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "lost-poacher" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "mire-toad" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "mossback-ancient" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "rootling" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "sap-ooze" });

            migrationBuilder.DeleteData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "thorn-hare" });

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "LootEntries",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "ashwalker-legguards");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "basalt-helm");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "bone-charm");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cindergrip-gauntlets");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cragstep-boots");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "eirwood-blade");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "emberguard-mail");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hollowroot-heart");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "mossbound-ring");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "patched-jerkin");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "scout-hood");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "sunstone-pendant");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "trail-pants");

            migrationBuilder.DeleteData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wisp-lantern");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "ashen-highlands");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ash-crawler");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ash-wraith");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bark-beetle");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "basalt-ram");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bog-leech");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "bramble-lynx");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "charred-hound");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "cinder-bat");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "cinderhorn-tyrant");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "crag-marauder");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "drowned-acolyte");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "dusk-moth");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "ember-fox");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "feral-boar");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "firecap-shaman");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "flame-serpent");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "greenfang-snake");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "grove-wisp");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "hollow-crow");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "hollowroot-warden");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "lost-poacher");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "magma-toad");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "mire-toad");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "molten-golem");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "mossback-ancient");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "obsidian-scorpion");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "pyre-cultist");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "rootling");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "rootvault-sentinel");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "sap-ooze");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "slag-beetle");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "smoke-vulture");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "spore-priest");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "sulfur-drake");

            migrationBuilder.DeleteData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "thorn-hare");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "MonsterTemplates");

            migrationBuilder.DropColumn(
                name: "Rank",
                table: "MonsterTemplates");

            migrationBuilder.DropColumn(
                name: "RequiredBossId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ItemTemplates");

            migrationBuilder.DropColumn(
                name: "DungeonRunId",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "CurrentHealth",
                table: "Characters");

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hunter-bow",
                column: "BaseAttackPower",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "iron-ring",
                columns: new[] { "Slot", "Type" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "leather-gloves",
                columns: new[] { "BaseAttackPower", "Slot", "Type" },
                values: new object[] { 0, 1, 3 });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "old-boots",
                columns: new[] { "Slot", "Type" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "rusty-sword",
                column: "BaseAttackPower",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wooden-staff",
                column: "BaseAttackPower",
                value: 4);

            migrationBuilder.UpdateData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "forest-rat" },
                column: "Weight",
                value: 45);

            migrationBuilder.UpdateData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "forest-spider" },
                column: "Weight",
                value: 30);

            migrationBuilder.UpdateData(
                table: "LocationMonsters",
                keyColumns: new[] { "LocationId", "MonsterTemplateId" },
                keyValues: new object[] { "eirwood-forest", "forest-wolf" },
                column: "Weight",
                value: 25);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "eirwood-forest",
                columns: new[] { "Description", "RecommendedLevelMax" },
                values: new object[] { "Ancient trees conceal beasts and forgotten paths.", 10 });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: "everfall",
                columns: new[] { "Description", "RecommendedLevelMax" },
                values: new object[] { "A walled city and a safe haven for new adventurers.", 10 });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-spider",
                columns: new[] { "Armor", "AttackPower", "ExperienceReward", "MaxGoldReward", "MaxHealth", "MinGoldReward" },
                values: new object[] { 3, 4, 28, 7, 23, 4 });

            migrationBuilder.UpdateData(
                table: "MonsterTemplates",
                keyColumn: "Id",
                keyValue: "forest-wolf",
                columns: new[] { "Armor", "AttackPower", "ExperienceReward", "MaxGoldReward", "MaxHealth", "MinGoldReward" },
                values: new object[] { 5, 5, 34, 9, 28, 5 });
        }
    }
}
