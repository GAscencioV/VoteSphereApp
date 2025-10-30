using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VoteSphereApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fixing_Political_Party_Relationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PoliticalAllianceRelationship",
                table: "PoliticalAllianceRelationship");

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessDate",
                table: "PoliticalAllianceRelationship",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "PoliticalAllianceRelationship",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PoliticalAllianceRelationship",
                table: "PoliticalAllianceRelationship",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PoliticalAllianceRelationship_MainPoliticalPartyId",
                table: "PoliticalAllianceRelationship",
                column: "MainPoliticalPartyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PoliticalAllianceRelationship",
                table: "PoliticalAllianceRelationship");

            migrationBuilder.DropIndex(
                name: "IX_PoliticalAllianceRelationship_MainPoliticalPartyId",
                table: "PoliticalAllianceRelationship");

            migrationBuilder.DropColumn(
                name: "ProcessDate",
                table: "PoliticalAllianceRelationship");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "PoliticalAllianceRelationship");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PoliticalAllianceRelationship",
                table: "PoliticalAllianceRelationship",
                columns: new[] { "MainPoliticalPartyId", "InvitedPoliticalPartyId" });
        }
    }
}
