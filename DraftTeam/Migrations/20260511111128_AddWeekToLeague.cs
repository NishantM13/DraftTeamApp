using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DraftTeam.Migrations
{
    /// <inheritdoc />
    public partial class AddWeekToLeague : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Week",
                table: "Leagues",
                type: "int",
                nullable: false,
                defaultValue: 1);

            // Ensure existing rows get Week = 1
            migrationBuilder.Sql("UPDATE Leagues SET Week = 1 WHERE Week IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Week",
                table: "Leagues");
        }
    }
}
