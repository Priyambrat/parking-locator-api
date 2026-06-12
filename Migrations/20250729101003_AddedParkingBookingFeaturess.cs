using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingLocator.Migrations
{
    /// <inheritdoc />
    public partial class AddedParkingBookingFeaturess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserFavoriteLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ParkingLocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFavoriteLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserFavoriteLocations_ParkingLocations_ParkingLocationId",
                        column: x => x.ParkingLocationId,
                        principalTable: "ParkingLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserFavoriteLocations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserFavoriteLocations_ParkingLocationId",
                table: "UserFavoriteLocations",
                column: "ParkingLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserFavoriteLocations_UserId",
                table: "UserFavoriteLocations",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserFavoriteLocations");
        }
    }
}
