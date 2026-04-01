using System;
using CravePlan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CravePlan.Infrastructure.Data.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260401215717_AddDishImageAndAssignment")]
    public partial class AddDishImageAndAssignment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DishImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DishImageAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MenuId = table.Column<Guid>(type: "uuid", nullable: false),
                    MenuItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    DishImageId = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishImageAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DishImageAssignments_DishImages_DishImageId",
                        column: x => x.DishImageId,
                        principalTable: "DishImages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DishImageAssignments_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DishImageAssignments_Menus_MenuId",
                        column: x => x.MenuId,
                        principalTable: "Menus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DishImageAssignments_DishImageId",
                table: "DishImageAssignments",
                column: "DishImageId");

            migrationBuilder.CreateIndex(
                name: "IX_DishImageAssignments_MenuId_MenuItemId_DishImageId",
                table: "DishImageAssignments",
                columns: new[] { "MenuId", "MenuItemId", "DishImageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DishImageAssignments_MenuItemId",
                table: "DishImageAssignments",
                column: "MenuItemId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DishImageAssignments");

            migrationBuilder.DropTable(
                name: "DishImages");
        }
    }
}