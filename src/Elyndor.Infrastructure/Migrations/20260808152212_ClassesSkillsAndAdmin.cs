using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Elyndor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ClassesSkillsAndAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TurnNumber",
                table: "Encounters",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<bool>(
                name: "IsClassSelected",
                table: "Characters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "SkillTemplates",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Class = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Icon = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    UnlockLevel = table.Column<int>(type: "integer", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    DamagePercent = table.Column<int>(type: "integer", nullable: false),
                    ArmorPenetrationPercent = table.Column<int>(type: "integer", nullable: false),
                    IncomingDamagePercent = table.Column<int>(type: "integer", nullable: false),
                    HealingPercent = table.Column<int>(type: "integer", nullable: false),
                    MissChanceBasisPoints = table.Column<int>(type: "integer", nullable: false),
                    CooldownTurns = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EncounterSkillCooldowns",
                columns: table => new
                {
                    EncounterId = table.Column<Guid>(type: "uuid", nullable: false),
                    SkillTemplateId = table.Column<string>(type: "character varying(64)", nullable: false),
                    AvailableAtTurn = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterSkillCooldowns", x => new { x.EncounterId, x.SkillTemplateId });
                    table.ForeignKey(
                        name: "FK_EncounterSkillCooldowns_Encounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EncounterSkillCooldowns_SkillTemplates_SkillTemplateId",
                        column: x => x.SkillTemplateId,
                        principalTable: "SkillTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "SkillTemplates",
                columns: new[] { "Id", "ArmorPenetrationPercent", "Class", "CooldownTurns", "DamagePercent", "Description", "HealingPercent", "Icon", "IncomingDamagePercent", "MissChanceBasisPoints", "Name", "SortOrder", "UnlockLevel" },
                values: new object[,]
                {
                    { "archer-aimed-shot", 35, 2, 1, 135, "Наносит 135% урона и игнорирует 35% брони.", 0, "➶", 100, 0, "Прицельный выстрел", 1, 1 },
                    { "archer-arrow-rain", 25, 2, 3, 250, "Наносит 250% урона, но часть стрел может пройти мимо.", 0, "↟", 100, 2000, "Ливень стрел", 5, 8 },
                    { "archer-double-shot", 15, 2, 2, 175, "Две быстрые стрелы наносят 175% урона.", 0, "⇶", 100, 0, "Двойной выстрел", 3, 3 },
                    { "archer-evasive-shot", 0, 2, 2, 80, "Наносит 80% урона и снижает ответный урон на 70%.", 0, "➹", 30, 0, "Ускользающий выстрел", 2, 1 },
                    { "archer-hunters-mark", 60, 2, 3, 205, "Точный выстрел наносит 205% урона сквозь броню.", 0, "◎", 100, 0, "Метка охотника", 4, 5 },
                    { "mage-chain-lightning", 40, 1, 2, 180, "Наносит 180% урона, пробивая 40% брони.", 0, "ϟ", 100, 0, "Цепная молния", 3, 3 },
                    { "mage-firebolt", 30, 1, 1, 140, "Наносит 140% урона и игнорирует 30% брони.", 0, "✹", 100, 0, "Огненная стрела", 1, 1 },
                    { "mage-ice-barrier", 0, 1, 2, 65, "Наносит 65% урона и снижает ответный урон на 65%.", 0, "❄", 35, 0, "Ледяной барьер", 2, 1 },
                    { "mage-life-drain", 25, 1, 3, 115, "Наносит 115% урона и восстанавливает 25% здоровья.", 25, "☽", 100, 0, "Поглощение жизни", 4, 5 },
                    { "mage-meteor", 50, 1, 3, 270, "Наносит 270% урона, но требует точного расчёта.", 0, "☄", 100, 2500, "Метеор", 5, 8 },
                    { "warrior-armor-break", 50, 0, 2, 165, "Наносит 165% урона и игнорирует половину брони.", 0, "✦", 100, 0, "Раскол брони", 3, 3 },
                    { "warrior-cleave", 0, 0, 1, 130, "Тяжёлый взмах наносит 130% урона.", 0, "⚔", 100, 0, "Рассекающий удар", 1, 1 },
                    { "warrior-crushing-blow", 20, 0, 3, 240, "Наносит 240% урона, но может промахнуться.", 0, "◆", 100, 2000, "Сокрушающий удар", 5, 8 },
                    { "warrior-second-wind", 0, 0, 3, 80, "Наносит 80% урона и восстанавливает 20% здоровья.", 20, "✚", 80, 0, "Второе дыхание", 4, 5 },
                    { "warrior-shield-wall", 0, 0, 2, 70, "Наносит 70% урона и снижает ответный урон на 60%.", 0, "◈", 40, 0, "Стена щитов", 2, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EncounterSkillCooldowns_SkillTemplateId",
                table: "EncounterSkillCooldowns",
                column: "SkillTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillTemplates_Class_SortOrder",
                table: "SkillTemplates",
                columns: new[] { "Class", "SortOrder" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EncounterSkillCooldowns");

            migrationBuilder.DropTable(
                name: "SkillTemplates");

            migrationBuilder.DropColumn(
                name: "TurnNumber",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "IsClassSelected",
                table: "Characters");
        }
    }
}
