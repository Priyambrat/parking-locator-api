using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingLocator.Migrations
{
    /// <inheritdoc />
    public partial class AddedParkingBookingFeaturesss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFavoriteLocations_ParkingLocations_ParkingLocationId",
                table: "UserFavoriteLocations");

            migrationBuilder.AlterColumn<int>(
                name: "ParkingLocationId",
                table: "UserFavoriteLocations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFavoriteLocations_ParkingLocations_ParkingLocationId",
                table: "UserFavoriteLocations",
                column: "ParkingLocationId",
                principalTable: "ParkingLocations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFavoriteLocations_ParkingLocations_ParkingLocationId",
                table: "UserFavoriteLocations");

            migrationBuilder.AlterColumn<int>(
                name: "ParkingLocationId",
                table: "UserFavoriteLocations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserFavoriteLocations_ParkingLocations_ParkingLocationId",
                table: "UserFavoriteLocations",
                column: "ParkingLocationId",
                principalTable: "ParkingLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
