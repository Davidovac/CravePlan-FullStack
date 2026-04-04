using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CravePlan.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAnnouncementToWorkSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Announcement",
                table: "WorkSchedules",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Announcement",
                table: "WorkSchedules");
        }
    }
}
