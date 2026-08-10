using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelBuddy.Migrations
{
    /// <inheritdoc />
    public partial class Separate_Metricas_Object : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SearchCityRequestId",
                table: "AppDestinationApiSearchMetricas",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "AppSearchCityRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CityPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinPopulation = table.Column<int>(type: "int", nullable: true),
                    ApiId = table.Column<int>(type: "int", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSearchCityRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSearchEventsRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSearchEventsRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppEventsApiSearchMetricas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SearchEventRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResponseTimeMs = table.Column<double>(type: "float", nullable: false),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppEventsApiSearchMetricas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppEventsApiSearchMetricas_AppSearchEventsRequests_SearchEventRequestId",
                        column: x => x.SearchEventRequestId,
                        principalTable: "AppSearchEventsRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppDestinationApiSearchMetricas_SearchCityRequestId",
                table: "AppDestinationApiSearchMetricas",
                column: "SearchCityRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AppEventsApiSearchMetricas_SearchEventRequestId",
                table: "AppEventsApiSearchMetricas",
                column: "SearchEventRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppDestinationApiSearchMetricas_AppSearchCityRequests_SearchCityRequestId",
                table: "AppDestinationApiSearchMetricas",
                column: "SearchCityRequestId",
                principalTable: "AppSearchCityRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppDestinationApiSearchMetricas_AppSearchCityRequests_SearchCityRequestId",
                table: "AppDestinationApiSearchMetricas");

            migrationBuilder.DropTable(
                name: "AppEventsApiSearchMetricas");

            migrationBuilder.DropTable(
                name: "AppSearchCityRequests");

            migrationBuilder.DropTable(
                name: "AppSearchEventsRequests");

            migrationBuilder.DropIndex(
                name: "IX_AppDestinationApiSearchMetricas_SearchCityRequestId",
                table: "AppDestinationApiSearchMetricas");

            migrationBuilder.DropColumn(
                name: "SearchCityRequestId",
                table: "AppDestinationApiSearchMetricas");
        }
    }
}
