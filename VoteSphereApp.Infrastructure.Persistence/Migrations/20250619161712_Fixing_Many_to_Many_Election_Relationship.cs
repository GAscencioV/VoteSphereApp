using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VoteSphereApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fixing_Many_to_Many_Election_Relationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ElectionPoliticalParty");

            migrationBuilder.CreateTable(
                name: "ElectionPoliticalParties",
                columns: table => new
                {
                    ElectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoliticalPartyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElectionPoliticalParties", x => new { x.ElectionId, x.PoliticalPartyId });
                    table.ForeignKey(
                        name: "FK_ElectionPoliticalParties_Elections_ElectionId",
                        column: x => x.ElectionId,
                        principalTable: "Elections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ElectionPoliticalParties_PoliticalParties_PoliticalPartyId",
                        column: x => x.PoliticalPartyId,
                        principalTable: "PoliticalParties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ElectionPoliticalParties_PoliticalPartyId",
                table: "ElectionPoliticalParties",
                column: "PoliticalPartyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ElectionPoliticalParties");

            migrationBuilder.CreateTable(
                name: "ElectionPoliticalParty",
                columns: table => new
                {
                    ElectionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoliticalPartiesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElectionPoliticalParty", x => new { x.ElectionsId, x.PoliticalPartiesId });
                    table.ForeignKey(
                        name: "FK_ElectionPoliticalParty_Elections_ElectionsId",
                        column: x => x.ElectionsId,
                        principalTable: "Elections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ElectionPoliticalParty_PoliticalParties_PoliticalPartiesId",
                        column: x => x.PoliticalPartiesId,
                        principalTable: "PoliticalParties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ElectionPoliticalParty_PoliticalPartiesId",
                table: "ElectionPoliticalParty",
                column: "PoliticalPartiesId");
        }
    }
}
