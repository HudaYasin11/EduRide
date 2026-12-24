using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduRideCode.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovedAtToUse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Columns Status, ApprovedAt, ApprovedByAdminId were already added by 20260529092430_AddUserStatus.
            // Use safe ALTERs so this migration works cleanly on both fresh and partially migrated databases.
            migrationBuilder.Sql(@"
                SET @fk := (SELECT CONSTRAINT_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
                            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Challans'
                            AND CONSTRAINT_NAME = 'FK_Challans_Buses_BusId' AND CONSTRAINT_TYPE = 'FOREIGN KEY');
                SET @sql := IF(@fk IS NOT NULL, 'ALTER TABLE `Challans` DROP FOREIGN KEY `FK_Challans_Buses_BusId`', 'SELECT 1');
                PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.AlterColumn<int>(
                name: "BusId",
                table: "Challans",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.Sql(@"
                SET @idx := (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
                             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Users' AND INDEX_NAME = 'IX_Users_ApprovedByAdminId');
                SET @sql := IF(@idx = 0, 'CREATE INDEX `IX_Users_ApprovedByAdminId` ON `Users` (`ApprovedByAdminId`)', 'SELECT 1');
                PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.Sql(@"
                SET @idx := (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
                             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Admins' AND INDEX_NAME = 'IX_Admins_UserId');
                SET @sql := IF(@idx = 0, 'CREATE UNIQUE INDEX `IX_Admins_UserId` ON `Admins` (`UserId`)', 'SELECT 1');
                PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.AddForeignKey(
                name: "FK_Challans_Buses_BusId",
                table: "Challans",
                column: "BusId",
                principalTable: "Buses",
                principalColumn: "BusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Admins_ApprovedByAdminId",
                table: "Users",
                column: "ApprovedByAdminId",
                principalTable: "Admins",
                principalColumn: "AdminId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Challans_Buses_BusId",
                table: "Challans");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Admins_ApprovedByAdminId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_ApprovedByAdminId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Admins_UserId",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ApprovedByAdminId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Users");

            migrationBuilder.AlterColumn<int>(
                name: "BusId",
                table: "Challans",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Admins_UserId",
                table: "Admins",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Challans_Buses_BusId",
                table: "Challans",
                column: "BusId",
                principalTable: "Buses",
                principalColumn: "BusId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
