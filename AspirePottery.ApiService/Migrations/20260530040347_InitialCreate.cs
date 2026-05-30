using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspirePottery.ApiService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KilnFirings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FiringDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TemperatureFahrenheit = table.Column<int>(type: "int", nullable: false),
                    FiringType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KilnFirings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PotteryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClayType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ArtistName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PictureBlobName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PotteryItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KilnFiringItems",
                columns: table => new
                {
                    KilnFiringId = table.Column<int>(type: "int", nullable: false),
                    PotteryItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KilnFiringItems", x => new { x.KilnFiringId, x.PotteryItemId });
                    table.ForeignKey(
                        name: "FK_KilnFiringItems_KilnFirings_KilnFiringId",
                        column: x => x.KilnFiringId,
                        principalTable: "KilnFirings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KilnFiringItems_PotteryItems_PotteryItemId",
                        column: x => x.PotteryItemId,
                        principalTable: "PotteryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KilnFiringItems_PotteryItemId",
                table: "KilnFiringItems",
                column: "PotteryItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KilnFiringItems");

            migrationBuilder.DropTable(
                name: "KilnFirings");

            migrationBuilder.DropTable(
                name: "PotteryItems");
        }
    }
}
