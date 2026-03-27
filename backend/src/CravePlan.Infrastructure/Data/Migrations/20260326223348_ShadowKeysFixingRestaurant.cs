using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CravePlan.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ShadowKeysFixingRestaurant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MenuItems_MenuSections_MenuSectionId1",
                table: "MenuItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Menus_Restaurants_RestaurantId1",
                table: "Menus");

            migrationBuilder.DropForeignKey(
                name: "FK_MenuSections_Menus_MenuId1",
                table: "MenuSections");

            migrationBuilder.DropForeignKey(
                name: "FK_RestaurantTags_Restaurants_RestaurantId1",
                table: "RestaurantTags");

            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Restaurants_RestaurantId1",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_RestaurantId1",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantTags_RestaurantId1",
                table: "RestaurantTags");

            migrationBuilder.DropIndex(
                name: "IX_MenuSections_MenuId1",
                table: "MenuSections");

            migrationBuilder.DropIndex(
                name: "IX_Menus_RestaurantId1",
                table: "Menus");

            migrationBuilder.DropIndex(
                name: "IX_MenuItems_MenuSectionId1",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "RestaurantId1",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "RestaurantId1",
                table: "RestaurantTags");

            migrationBuilder.DropColumn(
                name: "MenuId1",
                table: "MenuSections");

            migrationBuilder.DropColumn(
                name: "RestaurantId1",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "MenuSectionId1",
                table: "MenuItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RestaurantId1",
                table: "Tables",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RestaurantId1",
                table: "RestaurantTags",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MenuId1",
                table: "MenuSections",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RestaurantId1",
                table: "Menus",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MenuSectionId1",
                table: "MenuItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tables_RestaurantId1",
                table: "Tables",
                column: "RestaurantId1");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantTags_RestaurantId1",
                table: "RestaurantTags",
                column: "RestaurantId1");

            migrationBuilder.CreateIndex(
                name: "IX_MenuSections_MenuId1",
                table: "MenuSections",
                column: "MenuId1");

            migrationBuilder.CreateIndex(
                name: "IX_Menus_RestaurantId1",
                table: "Menus",
                column: "RestaurantId1");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_MenuSectionId1",
                table: "MenuItems",
                column: "MenuSectionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_MenuItems_MenuSections_MenuSectionId1",
                table: "MenuItems",
                column: "MenuSectionId1",
                principalTable: "MenuSections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_Restaurants_RestaurantId1",
                table: "Menus",
                column: "RestaurantId1",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MenuSections_Menus_MenuId1",
                table: "MenuSections",
                column: "MenuId1",
                principalTable: "Menus",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RestaurantTags_Restaurants_RestaurantId1",
                table: "RestaurantTags",
                column: "RestaurantId1",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Restaurants_RestaurantId1",
                table: "Tables",
                column: "RestaurantId1",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }
    }
}
