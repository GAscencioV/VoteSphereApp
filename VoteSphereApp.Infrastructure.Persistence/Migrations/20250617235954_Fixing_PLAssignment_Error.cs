using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VoteSphereApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fixing_PLAssignment_Error : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PoliticalLeaderAssignments",
                table: "PoliticalLeaderAssignments");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PoliticalLeaderAssignments",
                table: "PoliticalLeaderAssignments",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PoliticalLeaderAssignments_UserId",
                table: "PoliticalLeaderAssignments",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PoliticalLeaderAssignments",
                table: "PoliticalLeaderAssignments");

            migrationBuilder.DropIndex(
                name: "IX_PoliticalLeaderAssignments_UserId",
                table: "PoliticalLeaderAssignments");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PoliticalLeaderAssignments",
                table: "PoliticalLeaderAssignments",
                columns: new[] { "UserId", "PoliticalPartyId" });
        }
    }
}
