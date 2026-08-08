using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Elyndor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItemTemplates",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Slot = table.Column<int>(type: "integer", nullable: false),
                    BaseAttackPower = table.Column<int>(type: "integer", nullable: false),
                    BaseArmor = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    RecommendedLevelMin = table.Column<int>(type: "integer", nullable: false),
                    RecommendedLevelMax = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonsterTemplates",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MaxHealth = table.Column<int>(type: "integer", nullable: false),
                    Armor = table.Column<int>(type: "integer", nullable: false),
                    AttackPower = table.Column<int>(type: "integer", nullable: false),
                    ExperienceReward = table.Column<int>(type: "integer", nullable: false),
                    MinGoldReward = table.Column<int>(type: "integer", nullable: false),
                    MaxGoldReward = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonsterTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TelegramUserId = table.Column<long>(type: "bigint", nullable: true),
                    DisplayName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationMonsters",
                columns: table => new
                {
                    LocationId = table.Column<string>(type: "character varying(64)", nullable: false),
                    MonsterTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    Weight = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationMonsters", x => new { x.LocationId, x.MonsterTemplateId });
                    table.ForeignKey(
                        name: "FK_LocationMonsters_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LocationMonsters_MonsterTemplates_MonsterTemplateId",
                        column: x => x.MonsterTemplateId,
                        principalTable: "MonsterTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LootEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MonsterTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    ItemTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    ChanceBasisPoints = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LootEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LootEntries_ItemTemplates_ItemTemplateId",
                        column: x => x.ItemTemplateId,
                        principalTable: "ItemTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LootEntries_MonsterTemplates_MonsterTemplateId",
                        column: x => x.MonsterTemplateId,
                        principalTable: "MonsterTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Class = table.Column<int>(type: "integer", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    Experience = table.Column<long>(type: "bigint", nullable: false),
                    Gold = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<string>(type: "character varying(64)", nullable: false),
                    Version = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Characters_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Characters_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacterStats",
                columns: table => new
                {
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Strength = table.Column<int>(type: "integer", nullable: false),
                    Dexterity = table.Column<int>(type: "integer", nullable: false),
                    Intelligence = table.Column<int>(type: "integer", nullable: false),
                    Vitality = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterStats", x => x.CharacterId);
                    table.ForeignKey(
                        name: "FK_CharacterStats_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Encounters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    MonsterTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    MonsterHealth = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encounters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Encounters_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Encounters_MonsterTemplates_MonsterTemplateId",
                        column: x => x.MonsterTemplateId,
                        principalTable: "MonsterTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemInstances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    Rarity = table.Column<int>(type: "integer", nullable: false),
                    AttackPower = table.Column<int>(type: "integer", nullable: false),
                    Armor = table.Column<int>(type: "integer", nullable: false),
                    IsEquipped = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemInstances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemInstances_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemInstances_ItemTemplates_ItemTemplateId",
                        column: x => x.ItemTemplateId,
                        principalTable: "ItemTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ItemTemplates",
                columns: new[] { "Id", "BaseArmor", "BaseAttackPower", "Name", "Slot", "Type" },
                values: new object[,]
                {
                    { "hunter-bow", 0, 4, "Hunter Bow", 0, 2 },
                    { "iron-ring", 1, 1, "Iron Ring", 3, 5 },
                    { "leather-gloves", 2, 0, "Leather Gloves", 1, 3 },
                    { "old-boots", 2, 0, "Old Boots", 2, 4 },
                    { "rusty-sword", 0, 4, "Rusty Sword", 0, 0 },
                    { "wooden-staff", 0, 4, "Wooden Staff", 0, 1 }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "Description", "Name", "RecommendedLevelMax", "RecommendedLevelMin", "Type" },
                values: new object[,]
                {
                    { "eirwood-forest", "Ancient trees conceal beasts and forgotten paths.", "Eirwood Forest", 10, 1, 1 },
                    { "everfall", "A walled city and a safe haven for new adventurers.", "Everfall", 10, 1, 0 }
                });

            migrationBuilder.InsertData(
                table: "MonsterTemplates",
                columns: new[] { "Id", "Armor", "AttackPower", "ExperienceReward", "MaxGoldReward", "MaxHealth", "MinGoldReward", "Name" },
                values: new object[,]
                {
                    { "forest-rat", 2, 3, 22, 6, 18, 3, "Forest Rat" },
                    { "forest-spider", 3, 4, 28, 7, 23, 4, "Forest Spider" },
                    { "forest-wolf", 5, 5, 34, 9, 28, 5, "Forest Wolf" }
                });

            migrationBuilder.InsertData(
                table: "LocationMonsters",
                columns: new[] { "LocationId", "MonsterTemplateId", "Weight" },
                values: new object[,]
                {
                    { "eirwood-forest", "forest-rat", 45 },
                    { "eirwood-forest", "forest-spider", 30 },
                    { "eirwood-forest", "forest-wolf", 25 }
                });

            migrationBuilder.InsertData(
                table: "LootEntries",
                columns: new[] { "Id", "ChanceBasisPoints", "ItemTemplateId", "MonsterTemplateId" },
                values: new object[,]
                {
                    { 1, 900, "iron-ring", "forest-rat" },
                    { 2, 1500, "old-boots", "forest-rat" },
                    { 3, 1300, "rusty-sword", "forest-wolf" },
                    { 4, 1100, "hunter-bow", "forest-wolf" },
                    { 5, 1200, "wooden-staff", "forest-spider" },
                    { 6, 1500, "leather-gloves", "forest-spider" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Characters_LocationId",
                table: "Characters",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Characters_UserId",
                table: "Characters",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_CharacterId_Status",
                table: "Encounters",
                columns: new[] { "CharacterId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_MonsterTemplateId",
                table: "Encounters",
                column: "MonsterTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemInstances_CharacterId_IsEquipped",
                table: "ItemInstances",
                columns: new[] { "CharacterId", "IsEquipped" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemInstances_ItemTemplateId",
                table: "ItemInstances",
                column: "ItemTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationMonsters_MonsterTemplateId",
                table: "LocationMonsters",
                column: "MonsterTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_LootEntries_ItemTemplateId",
                table: "LootEntries",
                column: "ItemTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_LootEntries_MonsterTemplateId",
                table: "LootEntries",
                column: "MonsterTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TelegramUserId",
                table: "Users",
                column: "TelegramUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CharacterStats");

            migrationBuilder.DropTable(
                name: "Encounters");

            migrationBuilder.DropTable(
                name: "ItemInstances");

            migrationBuilder.DropTable(
                name: "LocationMonsters");

            migrationBuilder.DropTable(
                name: "LootEntries");

            migrationBuilder.DropTable(
                name: "Characters");

            migrationBuilder.DropTable(
                name: "ItemTemplates");

            migrationBuilder.DropTable(
                name: "MonsterTemplates");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
