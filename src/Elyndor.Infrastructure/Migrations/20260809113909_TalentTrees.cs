using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elyndor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TalentTrees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManaCost",
                table: "SkillTemplates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentMana",
                table: "Characters",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CharacterTalents",
                columns: table => new
                {
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    TalentId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Rank = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterTalents", x => new { x.CharacterId, x.TalentId });
                    table.ForeignKey(
                        name: "FK_CharacterTalents_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "archer-aimed-shot",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "archer-arrow-rain",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "archer-double-shot",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "archer-evasive-shot",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "archer-hunters-mark",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "mage-chain-lightning",
                column: "ManaCost",
                value: 16);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "mage-firebolt",
                column: "ManaCost",
                value: 8);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "mage-ice-barrier",
                column: "ManaCost",
                value: 10);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "mage-life-drain",
                column: "ManaCost",
                value: 18);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "mage-meteor",
                column: "ManaCost",
                value: 26);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "warrior-armor-break",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "warrior-cleave",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "warrior-crushing-blow",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "warrior-second-wind",
                column: "ManaCost",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SkillTemplates",
                keyColumn: "Id",
                keyValue: "warrior-shield-wall",
                column: "ManaCost",
                value: 0);

            migrationBuilder.Sql("""
                UPDATE "Characters" AS c
                SET "CurrentMana" = 30 + s."Intelligence" * 5
                FROM "CharacterStats" AS s
                WHERE c."Id" = s."CharacterId" AND c."Class" = 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CharacterTalents");

            migrationBuilder.DropColumn(
                name: "ManaCost",
                table: "SkillTemplates");

            migrationBuilder.DropColumn(
                name: "CurrentMana",
                table: "Characters");
        }
    }
}
