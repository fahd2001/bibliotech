using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliothequeTP3.Migrations
{
    /// <inheritdoc />
    public partial class EnableCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Emprunts_Usagers_UsagerId",
                table: "Emprunts");

            migrationBuilder.AddForeignKey(
                name: "FK_Emprunts_Usagers_UsagerId",
                table: "Emprunts",
                column: "UsagerId",
                principalTable: "Usagers",
                principalColumn: "UsagerId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Emprunts_Usagers_UsagerId",
                table: "Emprunts");

            migrationBuilder.AddForeignKey(
                name: "FK_Emprunts_Usagers_UsagerId",
                table: "Emprunts",
                column: "UsagerId",
                principalTable: "Usagers",
                principalColumn: "UsagerId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
