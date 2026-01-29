using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelBuddy.Migrations
{
    /// <inheritdoc />
    public partial class RemovedUnusedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppCalifications_AbpUsers_UserId",
                table: "AppCalifications");

            migrationBuilder.DropForeignKey(
                name: "FK_AppFavDestinations_AbpUsers_UserId",
                table: "AppFavDestinations");

            migrationBuilder.DropForeignKey(
                name: "FK_AppTravelExperiences_AbpUsers_UserId",
                table: "AppTravelExperiences");

            migrationBuilder.DropIndex(
                name: "IX_AppTravelExperiences_UserId",
                table: "AppTravelExperiences");

            migrationBuilder.DropIndex(
                name: "IX_AppFavDestinations_UserId",
                table: "AppFavDestinations");

            migrationBuilder.DropIndex(
                name: "IX_AppCalifications_UserId",
                table: "AppCalifications");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AppTravelExperiences_UserId",
                table: "AppTravelExperiences",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppFavDestinations_UserId",
                table: "AppFavDestinations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppCalifications_UserId",
                table: "AppCalifications",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppCalifications_AbpUsers_UserId",
                table: "AppCalifications",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppFavDestinations_AbpUsers_UserId",
                table: "AppFavDestinations",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppTravelExperiences_AbpUsers_UserId",
                table: "AppTravelExperiences",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
