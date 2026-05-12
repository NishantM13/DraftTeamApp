using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DraftTeam.Migrations
{
    /// <inheritdoc />
    public partial class AddLeagueName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leagues_Users_OrganizerId",
                table: "Leagues");

            migrationBuilder.DropIndex(
                name: "IX_Leagues_OrganizerId",
                table: "Leagues");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Leagues",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Leagues");

            migrationBuilder.CreateIndex(
                name: "IX_Leagues_OrganizerId",
                table: "Leagues",
                column: "OrganizerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Leagues_Users_OrganizerId",
                table: "Leagues",
                column: "OrganizerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
