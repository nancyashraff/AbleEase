using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbleEaseInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class final500 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssessmentDate",
                table: "Assessments");

            migrationBuilder.AddColumn<DateTime>(
                name: "AssessmentDate",
                table: "AssessmentPatients",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssessmentDate",
                table: "AssessmentPatients");

            migrationBuilder.AddColumn<DateTime>(
                name: "AssessmentDate",
                table: "Assessments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
