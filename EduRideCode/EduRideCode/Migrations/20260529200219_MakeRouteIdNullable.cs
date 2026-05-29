using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduRideCode.Migrations
{
    /// <inheritdoc />
    public partial class MakeRouteIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Routes_RouteId",
                table: "Students");

            migrationBuilder.AlterColumn<int>(
                name: "RouteId",
                table: "Students",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Routes_RouteId",
                table: "Students",
                column: "RouteId",
                principalTable: "Routes",
                principalColumn: "RouteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Routes_RouteId",
                table: "Students");

            migrationBuilder.AlterColumn<int>(
                name: "RouteId",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Routes_RouteId",
                table: "Students",
                column: "RouteId",
                principalTable: "Routes",
                principalColumn: "RouteId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
