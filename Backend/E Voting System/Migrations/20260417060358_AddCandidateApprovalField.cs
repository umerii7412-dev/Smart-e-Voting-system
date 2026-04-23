using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Voting_System.Migrations
{
    /// <inheritdoc />
    public partial class AddCandidateApprovalField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AppliedAt",
                table: "Candidates",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "Candidates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Candidates",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppliedAt",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Candidates");
        }
    }
}
