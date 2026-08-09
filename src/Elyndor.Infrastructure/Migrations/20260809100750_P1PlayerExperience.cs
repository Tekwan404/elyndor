using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elyndor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class P1PlayerExperience : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BaseHealth",
                table: "ItemTemplates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Health",
                table: "ItemInstances",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "EconomyOperations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ItemsAffected = table.Column<int>(type: "integer", nullable: false),
                    GoldAmount = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EconomyOperations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EconomyOperations_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "ashwalker-legguards",
                column: "BaseHealth",
                value: 16);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "basalt-helm",
                column: "BaseHealth",
                value: 16);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "bone-charm",
                column: "BaseHealth",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cindergrip-gauntlets",
                column: "BaseHealth",
                value: 12);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "cragstep-boots",
                column: "BaseHealth",
                value: 12);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "eirwood-blade",
                column: "BaseHealth",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "emberguard-mail",
                column: "BaseHealth",
                value: 26);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hollowroot-heart",
                column: "BaseHealth",
                value: 14);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "hunter-bow",
                column: "BaseHealth",
                value: 0);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "iron-ring",
                column: "BaseHealth",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "leather-gloves",
                column: "BaseHealth",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "mossbound-ring",
                column: "BaseHealth",
                value: 6);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "old-boots",
                column: "BaseHealth",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "patched-jerkin",
                column: "BaseHealth",
                value: 10);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "rusty-sword",
                column: "BaseHealth",
                value: 0);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "scout-hood",
                column: "BaseHealth",
                value: 6);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "sunstone-pendant",
                column: "BaseHealth",
                value: 6);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "trail-pants",
                column: "BaseHealth",
                value: 6);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wisp-lantern",
                column: "BaseHealth",
                value: 4);

            migrationBuilder.UpdateData(
                table: "ItemTemplates",
                keyColumn: "Id",
                keyValue: "wooden-staff",
                column: "BaseHealth",
                value: 0);

            migrationBuilder.Sql("""
                UPDATE "ItemInstances" AS i
                SET "Health" = t."BaseHealth" * CASE i."Rarity"
                    WHEN 0 THEN 1 WHEN 1 THEN 2 WHEN 2 THEN 3 WHEN 3 THEN 5 ELSE 1 END
                FROM "ItemTemplates" AS t
                WHERE i."ItemTemplateId" = t."Id";
                """);

            migrationBuilder.CreateIndex(
                name: "IX_EconomyOperations_CharacterId_RequestId",
                table: "EconomyOperations",
                columns: new[] { "CharacterId", "RequestId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EconomyOperations");

            migrationBuilder.DropColumn(
                name: "BaseHealth",
                table: "ItemTemplates");

            migrationBuilder.DropColumn(
                name: "Health",
                table: "ItemInstances");
        }
    }
}
