using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduRideCode.Migrations
{
    /// <inheritdoc />
    public partial class MakeStudentIdNullableInComplaints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Buses_BusId",
                table: "Complaints");

            migrationBuilder.AlterColumn<int>(
                name: "BusId",
                table: "Complaints",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Buses_BusId",
                table: "Complaints",
                column: "BusId",
                principalTable: "Buses",
                principalColumn: "BusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Buses_BusId",
                table: "Complaints");

            migrationBuilder.AlterColumn<int>(
                name: "BusId",
                table: "Complaints",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Buses_BusId",
                table: "Complaints",
                column: "BusId",
                principalTable: "Buses",
                principalColumn: "BusId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
