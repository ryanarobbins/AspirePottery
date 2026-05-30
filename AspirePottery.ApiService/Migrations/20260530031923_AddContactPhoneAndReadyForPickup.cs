using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspirePottery.ApiService.Migrations
{
    /// <inheritdoc />
    public partial class AddContactPhoneAndReadyForPickup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "PotteryItems",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "PotteryItems");
        }
    }
}
