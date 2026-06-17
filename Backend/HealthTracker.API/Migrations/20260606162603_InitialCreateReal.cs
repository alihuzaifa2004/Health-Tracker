using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthTracker.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateReal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CalorieLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    CaloriesConsumed = table.Column<decimal>(type: "TEXT", nullable: false),
                    CaloriesBurned = table.Column<decimal>(type: "TEXT", nullable: false),
                    LogDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalorieLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalorieLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StepLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    Steps = table.Column<int>(type: "INTEGER", nullable: false),
                    DistanceKm = table.Column<decimal>(type: "TEXT", nullable: false),
                    LogDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StepLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StepLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WaterIntakeLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    AmountMl = table.Column<decimal>(type: "TEXT", nullable: false),
                    LogDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaterIntakeLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WaterIntakeLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ali@example.com", "Ali Raza" });

            migrationBuilder.InsertData(
                table: "CalorieLogs",
                columns: new[] { "Id", "CaloriesBurned", "CaloriesConsumed", "CreatedAt", "LogDate", "UserId" },
                values: new object[,]
                {
                    { 1, 250m, 1712m, new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, 405m, 2179m, new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, 402m, 1805m, new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, 214m, 2013m, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 5, 236m, 1721m, new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 6, 484m, 1635m, new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 7, 274m, 2013m, new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 8, 201m, 2256m, new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 9, 259m, 1907m, new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 10, 246m, 2101m, new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 11, 257m, 2118m, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 12, 368m, 1640m, new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 13, 346m, 1610m, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 14, 385m, 1656m, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 15, 399m, 2010m, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 16, 225m, 1602m, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 17, 384m, 2343m, new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 18, 256m, 1898m, new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 19, 318m, 1920m, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 20, 552m, 1615m, new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 21, 241m, 1729m, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 22, 253m, 1718m, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 23, 506m, 2389m, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 24, 595m, 2041m, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 25, 210m, 2343m, new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 26, 436m, 1772m, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 27, 242m, 1697m, new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 28, 203m, 2260m, new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 29, 570m, 1790m, new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 30, 450m, 2107m, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });

            migrationBuilder.InsertData(
                table: "StepLogs",
                columns: new[] { "Id", "CreatedAt", "DistanceKm", "LogDate", "Steps", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), 4.18m, new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), 8704, 1 },
                    { 2, new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), 8.33m, new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), 5562, 1 },
                    { 3, new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), 5.67m, new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), 6882, 1 },
                    { 4, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), 7.04m, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), 11327, 1 },
                    { 5, new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), 8.71m, new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), 10346, 1 },
                    { 6, new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), 9.34m, new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), 5329, 1 },
                    { 7, new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), 5.16m, new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), 4373, 1 },
                    { 8, new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), 8.64m, new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), 8821, 1 },
                    { 9, new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), 3.36m, new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), 4237, 1 },
                    { 10, new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), 8.41m, new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), 6249, 1 },
                    { 11, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 7.23m, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 4400, 1 },
                    { 12, new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), 7.40m, new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), 10359, 1 },
                    { 13, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), 3.48m, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), 6406, 1 },
                    { 14, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), 8.58m, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), 4108, 1 },
                    { 15, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), 8.80m, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), 4080, 1 },
                    { 16, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), 3.24m, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), 9887, 1 },
                    { 17, new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), 7.32m, new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), 7377, 1 },
                    { 18, new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), 8.55m, new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), 7932, 1 },
                    { 19, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), 7.11m, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), 12165, 1 },
                    { 20, new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), 5.33m, new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), 12619, 1 },
                    { 21, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), 5.33m, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), 8069, 1 },
                    { 22, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), 7.14m, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), 5940, 1 },
                    { 23, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), 8.00m, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), 10048, 1 },
                    { 24, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), 3.17m, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), 9857, 1 },
                    { 25, new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), 4.86m, new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), 5977, 1 },
                    { 26, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3.66m, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 7799, 1 },
                    { 27, new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), 5.27m, new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), 6891, 1 },
                    { 28, new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), 8.88m, new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), 4378, 1 },
                    { 29, new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), 4.96m, new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), 11607, 1 },
                    { 30, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), 5.08m, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), 5730, 1 }
                });

            migrationBuilder.InsertData(
                table: "WaterIntakeLogs",
                columns: new[] { "Id", "AmountMl", "CreatedAt", "LogDate", "UserId" },
                values: new object[,]
                {
                    { 1, 2335m, new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, 1767m, new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, 1728m, new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, 1764m, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 5, 1956m, new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 6, 2155m, new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 7, 2369m, new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 8, 2216m, new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 9, 2447m, new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 10, 2494m, new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 11, 1805m, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 12, 2122m, new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 13, 1705m, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 14, 2405m, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 15, 2014m, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 16, 1418m, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 17, 2678m, new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 18, 1462m, new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 19, 2145m, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 20, 2429m, new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 21, 2394m, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 22, 2486m, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 23, 2117m, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 24, 1805m, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 25, 1883m, new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 26, 1453m, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 27, 2790m, new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 28, 2451m, new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 29, 2654m, new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 30, 2163m, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CalorieLogs_UserId",
                table: "CalorieLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StepLogs_UserId",
                table: "StepLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WaterIntakeLogs_UserId",
                table: "WaterIntakeLogs",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalorieLogs");

            migrationBuilder.DropTable(
                name: "StepLogs");

            migrationBuilder.DropTable(
                name: "WaterIntakeLogs");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
