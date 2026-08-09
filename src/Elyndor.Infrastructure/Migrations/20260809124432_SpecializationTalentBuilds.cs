using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elyndor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SpecializationTalentBuilds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Старые узлы прямого урона меняют смысл в новой системе, поэтому их очки возвращаются.
            migrationBuilder.Sql("""
                DELETE FROM "CharacterTalents"
                WHERE "TalentId" NOT IN (
                    'war-vitality', 'war-armor', 'war-power',
                    'mage-mana', 'mage-intellect', 'mage-ward',
                    'archer-dexterity', 'archer-dodge', 'archer-health');
                UPDATE "CharacterTalents" SET "Rank" = 2 WHERE "Rank" > 2;
                """);

            migrationBuilder.AddColumn<bool>(
                name: "HasUsedFreeTalentReset",
                table: "Characters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Specialization",
                table: "Characters",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EncounterEffects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Target = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Stacks = table.Column<int>(type: "integer", nullable: false),
                    Potency = table.Column<int>(type: "integer", nullable: false),
                    RemainingTurns = table.Column<int>(type: "integer", nullable: false),
                    SourceTalentId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterEffects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncounterEffects_Encounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EncounterEffects_EncounterId_Target_Type",
                table: "EncounterEffects",
                columns: new[] { "EncounterId", "Target", "Type" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EncounterEffects");

            migrationBuilder.DropColumn(
                name: "HasUsedFreeTalentReset",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "Characters");
        }
    }
}
