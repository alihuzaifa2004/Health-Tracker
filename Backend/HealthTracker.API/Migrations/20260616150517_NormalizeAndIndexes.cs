using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthTracker.API.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WaterIntakeLogs_UserId",
                table: "WaterIntakeLogs");

            migrationBuilder.DropIndex(
                name: "IX_StepLogs_UserId",
                table: "StepLogs");

            migrationBuilder.DropIndex(
                name: "IX_CalorieLogs_UserId",
                table: "CalorieLogs");

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_WaterIntakeLogs_UserId_LogDate",
                table: "WaterIntakeLogs",
                columns: new[] { "UserId", "LogDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StepLogs_UserId_LogDate",
                table: "StepLogs",
                columns: new[] { "UserId", "LogDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CalorieLogs_UserId_LogDate",
                table: "CalorieLogs",
                columns: new[] { "UserId", "LogDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WaterIntakeLogs_UserId_LogDate",
                table: "WaterIntakeLogs");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_StepLogs_UserId_LogDate",
                table: "StepLogs");

            migrationBuilder.DropIndex(
                name: "IX_CalorieLogs_UserId_LogDate",
                table: "CalorieLogs");

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "CalorieLogs",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StepLogs",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "WaterIntakeLogs",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedAt", "LogDate" },
                values: new object[] { new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_WaterIntakeLogs_UserId",
                table: "WaterIntakeLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StepLogs_UserId",
                table: "StepLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CalorieLogs_UserId",
                table: "CalorieLogs",
                column: "UserId");
        }
    }
}
