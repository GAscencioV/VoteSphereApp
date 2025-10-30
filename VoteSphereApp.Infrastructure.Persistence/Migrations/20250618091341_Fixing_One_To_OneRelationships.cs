using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VoteSphereApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fixing_One_To_OneRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PoliticalPartyId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "PoliticalParties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ElectivePositionId",
                table: "Candidates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PoliticalPartyId",
                table: "Candidates",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Users_PoliticalPartyId",
                table: "Users",
                column: "PoliticalPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_ElectivePositionId",
                table: "Candidates",
                column: "ElectivePositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_PoliticalPartyId",
                table: "Candidates",
                column: "PoliticalPartyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidates_ElectivePositions_ElectivePositionId",
                table: "Candidates",
                column: "ElectivePositionId",
                principalTable: "ElectivePositions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidates_PoliticalParties_PoliticalPartyId",
                table: "Candidates",
                column: "PoliticalPartyId",
                principalTable: "PoliticalParties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_PoliticalParties_PoliticalPartyId",
                table: "Users",
                column: "PoliticalPartyId",
                principalTable: "PoliticalParties",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidates_ElectivePositions_ElectivePositionId",
                table: "Candidates");

            migrationBuilder.DropForeignKey(
                name: "FK_Candidates_PoliticalParties_PoliticalPartyId",
                table: "Candidates");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_PoliticalParties_PoliticalPartyId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_PoliticalPartyId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Candidates_ElectivePositionId",
                table: "Candidates");

            migrationBuilder.DropIndex(
                name: "IX_Candidates_PoliticalPartyId",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "PoliticalPartyId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ElectivePositionId",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "PoliticalPartyId",
                table: "Candidates");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "PoliticalParties",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
