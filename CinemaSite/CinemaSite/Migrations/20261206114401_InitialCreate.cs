using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CinemaSite.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Halls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: false),
                    Is3D = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halls", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Screenings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TicketPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FreeSeats = table.Column<int>(type: "int", nullable: false),
                    HallId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screenings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Screenings_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Halls",
                columns: new[] { "Id", "Is3D", "Name", "Seats" },
                values: new object[,]
                {
                    { 1, true, "Зала 1 (IMAX)", 220 },
                    { 2, true, "Зала 2", 120 },
                    { 3, false, "Зала 3 (VIP)", 24 },
                    { 4, false, "Зала 4", 80 }
                });

            migrationBuilder.InsertData(
                table: "Screenings",
                columns: new[] { "Id", "FreeSeats", "HallId", "MovieTitle", "StartTime", "TicketPrice" },
                values: new object[,]
                {
                    { 1, 0, 1, "Дюна: Частина друга", new DateTime(2026, 12, 10, 18, 30, 0, 0, DateTimeKind.Unspecified), 320m },
                    { 2, 47, 2, "Мавка. Справжній міф", new DateTime(2026, 12, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), 150m },
                    { 3, 6, 3, "Оппенгеймер", new DateTime(2026, 12, 10, 20, 15, 0, 0, DateTimeKind.Unspecified), 450m },
                    { 4, 82, 2, "Головоломка 2", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), 135.5m },
                    { 5, 0, 1, "Довбуш", new DateTime(2026, 12, 11, 19, 0, 0, 0, DateTimeKind.Unspecified), 280m },
                    { 6, 15, 4, "Інтерстеллар", new DateTime(2026, 12, 12, 21, 0, 0, 0, DateTimeKind.Unspecified), 199.99m },
                    { 7, 112, 1, "Аватар: Шлях води", new DateTime(2026, 12, 13, 16, 45, 0, 0, DateTimeKind.Unspecified), 350m },
                    { 8, 64, 2, "Мавка. Справжній міф", new DateTime(2026, 12, 13, 11, 0, 0, 0, DateTimeKind.Unspecified), 140m },
                    { 9, 150, 1, "Оппенгеймер", new DateTime(2026, 12, 14, 20, 0, 0, 0, DateTimeKind.Unspecified), 300m },
                    { 10, 40, 4, "Таємне життя домашніх тварин", new DateTime(2026, 12, 14, 13, 0, 0, 0, DateTimeKind.Unspecified), 110m },
                    { 11, 2, 3, "Дюна: Частина друга", new DateTime(2026, 12, 15, 21, 0, 0, 0, DateTimeKind.Unspecified), 480m },
                    { 12, 90, 2, "Головоломка 2", new DateTime(2026, 12, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), 135m },
                    { 13, 33, 4, "Довбуш", new DateTime(2026, 12, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), 180m },
                    { 14, 0, 1, "Інтерстеллар", new DateTime(2026, 12, 17, 19, 30, 0, 0, DateTimeKind.Unspecified), 260m },
                    { 15, 75, 2, "Аватар: Шлях води", new DateTime(2026, 12, 18, 17, 0, 0, 0, DateTimeKind.Unspecified), 220m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Halls_Name",
                table: "Halls",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Screenings_HallId_StartTime",
                table: "Screenings",
                columns: new[] { "HallId", "StartTime" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Screenings");

            migrationBuilder.DropTable(
                name: "Halls");
        }
    }
}
