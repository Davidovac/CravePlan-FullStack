using CravePlan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CravePlan.Infrastructure.Data.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260401215716_AddMenuSectionPriorityNumber")]
    public partial class AddMenuSectionPriorityNumber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PriorityNumber",
                table: "MenuSections",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
UPDATE ""MenuSections""
SET ""PriorityNumber"" = sub.rn
FROM (
    SELECT ""Id"", ROW_NUMBER() OVER (PARTITION BY ""MenuId"" ORDER BY ctid) AS rn
    FROM ""MenuSections""
) AS sub
WHERE ""MenuSections"".""Id"" = sub.""Id"";");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriorityNumber",
                table: "MenuSections");
        }
    }
}