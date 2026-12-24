using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduRideCode.Migrations
{
    /// <inheritdoc />
    public partial class SyncDriverSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Drivers_Buses_AssignedBusId",
                table: "Drivers");

            migrationBuilder.AlterColumn<int>(
                name: "AssignedBusId",
                table: "Drivers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Drivers_Buses_AssignedBusId",
                table: "Drivers",
                column: "AssignedBusId",
                principalTable: "Buses",
                principalColumn: "BusId");

            // Snapshot already contained Drivers.Status, so add it safely if the table lacks it
            migrationBuilder.Sql(@"
                SET @col := (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Drivers' AND COLUMN_NAME = 'Status');
                SET @sql := IF(@col = 0, 'ALTER TABLE `Drivers` ADD `Status` varchar(50) NOT NULL DEFAULT ''Active''', 'SELECT 1');
                PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Drivers_Buses_AssignedBusId",
                table: "Drivers");

            migrationBuilder.AlterColumn<int>(
                name: "AssignedBusId",
                table: "Drivers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Drivers_Buses_AssignedBusId",
                table: "Drivers",
                column: "AssignedBusId",
                principalTable: "Buses",
                principalColumn: "BusId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
