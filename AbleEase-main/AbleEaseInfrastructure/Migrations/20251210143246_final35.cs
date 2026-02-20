using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbleEaseInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class final35 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalInfos_Relatives_RelativeSSN",
                table: "MedicalInfos");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalInfos_Relatives_RelativeSSN",
                table: "MedicalInfos",
                column: "RelativeSSN",
                principalTable: "Relatives",
                principalColumn: "SSN",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalInfos_Relatives_RelativeSSN",
                table: "MedicalInfos");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalInfos_Relatives_RelativeSSN",
                table: "MedicalInfos",
                column: "RelativeSSN",
                principalTable: "Relatives",
                principalColumn: "SSN");
        }
    }
}
