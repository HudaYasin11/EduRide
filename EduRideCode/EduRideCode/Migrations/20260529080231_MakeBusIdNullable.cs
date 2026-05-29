using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduRideCode.Migrations
{
    public partial class MakeBusIdNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ONLY make BusId nullable - NO Status column
            migrationBuilder.AlterColumn<int>(
                name: "BusId",
                table: "Complaints",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "BusId",
                table: "Complaints",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}