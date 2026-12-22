using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaBooking.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSeatWidthUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SeatType_Width",
                table: "SeatTypes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Hall_GridColumns",
                table: "Halls");

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Width",
                value: 4);

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Width",
                value: 5);

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Width",
                value: 8);

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Width",
                value: 8);

            migrationBuilder.AddCheckConstraint(
                name: "CK_SeatType_Width",
                table: "SeatTypes",
                sql: "[Width] IN (4, 5, 8)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Hall_GridColumns",
                table: "Halls",
                sql: "[GridColumns] BETWEEN 4 AND 200");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SeatType_Width",
                table: "SeatTypes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Hall_GridColumns",
                table: "Halls");

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Width",
                value: 1);

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Width",
                value: 1);

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Width",
                value: 2);

            migrationBuilder.UpdateData(
                table: "SeatTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Width",
                value: 1);

            migrationBuilder.AddCheckConstraint(
                name: "CK_SeatType_Width",
                table: "SeatTypes",
                sql: "[Width] IN (1, 2)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Hall_GridColumns",
                table: "Halls",
                sql: "[GridColumns] BETWEEN 1 AND 60");
        }
    }
}
