using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CravePlan.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRestaurantTagExtension : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_RestaurantTags",
                table: "RestaurantTags");

            migrationBuilder.AlterColumn<Guid>(
                name: "TagId",
                table: "RestaurantTags",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "RestaurantTags",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "CustomTagTypeId",
                table: "RestaurantTags",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomValue",
                table: "RestaurantTags",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_RestaurantTags",
                table: "RestaurantTags",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantTags_CustomTagTypeId",
                table: "RestaurantTags",
                column: "CustomTagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantTags_RestaurantId",
                table: "RestaurantTags",
                column: "RestaurantId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RestaurantTags_StandardOrCustom",
                table: "RestaurantTags",
                sql: "(\"TagId\" IS NOT NULL AND \"CustomTagTypeId\" IS NULL AND \"CustomValue\" IS NULL) OR (\"TagId\" IS NULL AND \"CustomTagTypeId\" IS NOT NULL AND \"CustomValue\" IS NOT NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantTags_TagTypes_CustomTagTypeId",
                table: "RestaurantTags",
                column: "CustomTagTypeId",
                principalTable: "TagTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantTags_TagTypes_CustomTagTypeId",
                table: "RestaurantTags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RestaurantTags",
                table: "RestaurantTags");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantTags_CustomTagTypeId",
                table: "RestaurantTags");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantTags_RestaurantId",
                table: "RestaurantTags");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RestaurantTags_StandardOrCustom",
                table: "RestaurantTags");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "RestaurantTags");

            migrationBuilder.DropColumn(
                name: "CustomTagTypeId",
                table: "RestaurantTags");

            migrationBuilder.DropColumn(
                name: "CustomValue",
                table: "RestaurantTags");

            migrationBuilder.AlterColumn<Guid>(
                name: "TagId",
                table: "RestaurantTags",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_RestaurantTags",
                table: "RestaurantTags",
                columns: new[] { "RestaurantId", "TagId" });
        }
    }
}
