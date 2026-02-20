using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbleEaseInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class identityAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CaregiverSSN",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CenterSSN",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationSSN",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PatientSSN",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelativeSSN",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaregiverSSN",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CenterSSN",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "OrganizationSSN",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PatientSSN",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RelativeSSN",
                table: "AspNetUsers");
        }
    }
}
